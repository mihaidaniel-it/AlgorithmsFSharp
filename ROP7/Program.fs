open System
open System.IO
open System.Globalization

type Product = {
  Name: string
  Price: double
  Quantity: int
}

type DomainErrors =
  | UnexpectedError of string
  | FileError of string
  | ProductParseError
  | EmptyFile 

let handleError error =
  match error with
  | UnexpectedError message -> printfn "Unexpected error: %s" message
  | FileError path -> printfn "The file does not exist on path: %s" path
  | ProductParseError -> printfn "The product is not valid"
  | EmptyFile -> printfn "The file is empty"

let tryCatch f x exceptionHandler =
    try
      Ok (f x)
    with
      ex -> Error (exceptionHandler ex)

let rec foldResult f state list = 
  let successes, errors = state

  match list with
  | [] -> state
  | head :: tail ->
    match f head with
    | Ok value -> foldResult f (value :: successes, errors) tail
    | Error error -> foldResult f (successes, head :: errors) tail

let readFileLines filePath = tryCatch File.ReadAllLines filePath (fun _ -> FileError filePath)

let (|ParseProduct|_|) (line: string) =
    match line.Split(';') with
    | [| name; price; quantity |] -> 
      match Double.TryParse(price, NumberStyles.Float, CultureInfo.InvariantCulture), Int32.TryParse(quantity) with
      | (true, price), (true, quantity) -> Some { Name = name; Price = price; Quantity = quantity }
      | _ -> None
    | _ -> None

let collectProduct (line: string) =
    match line with
    | ParseProduct product -> Ok product
    | _ -> Error ProductParseError

let parseFile (fileList: string list) = foldResult collectProduct ([], []) fileList

let printParsedFile (products, productsError) =
  printfn "Correct products:"
  products |> List.iter (fun el -> printfn "Name: %s | Price: %f | Quantity: %d" el.Name el.Price el.Quantity)
  printfn "Incorrect products:"
  productsError |> List.iter (fun error -> printfn "%A" error)

let runProgramm =
  readFileLines
  >> Result.map Array.toList
  >> Result.map parseFile
  >> Result.map printParsedFile
  >> Result.mapError handleError
  >> ignore
runProgramm "ROP7/products.txt"