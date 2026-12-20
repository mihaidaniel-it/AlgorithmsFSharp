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
  match list with
  | [] -> Ok state
  | head :: tail ->
    match f head with
    | Ok value ->
      let successes, errors = state
      foldResult f (value :: successes, errors) tail
    | Error error ->
      let successes, errors = state
      foldResult f (successes, (error, head) :: errors) tail

let ifFileExists filePath = tryCatch (File.ReadAllLines >> Array.toList) filePath (fun _ -> FileError filePath)

let (|ProductValues|_|) (line: string) =
    match line.Split(';') with
    | [| name; price; quantity |] -> Some (name, price, quantity)
    | _ -> None

let (|ProductValidation|_|) (name: string, price: string, quantity: string) =
    match Double.TryParse(price, NumberStyles.Float, CultureInfo.InvariantCulture), Int32.TryParse(quantity) with
    | (true, price), (true, quantity) -> Some { Name = name; Price = price; Quantity = quantity }
    | _ -> None

let collectProduct (line: string) =
    match line with
    | ProductValues (ProductValidation product) -> Ok product
    | _ -> Error ProductParseError

let parseFile (fileList: string list) = foldResult collectProduct ([], []) fileList

let printResult (products, productsError) =
  printfn "Correct products:"
  products |> List.iter (fun el -> printfn "Name: %s | Price: %f | Quantity: %d" el.Name el.Price el.Quantity)
  productsError |> List.iter (fun (error, line) -> printfn "%A: %s" error line)

let runProgramm =
  ifFileExists
  >> Result.bind parseFile
  >> Result.map printResult
  >> Result.mapError handleError
  >> ignore
runProgramm "ROP7/products_empty.txt"
runProgramm "ROP7/products.txt"
runProgramm "ROP7/products_error.txt"
runProgramm "ROP7/path_error.txt"