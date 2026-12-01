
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

let handleError error =
  match error with
  | UnexpectedError message -> printfn "Unexpected error: %s" message

let tryCatch f x =
  try
    Ok (f x)
  with
    ex -> Error (UnexpectedError ex.Message)

let rec foldResult f state list =
  match list with
  | [] -> Ok state
  | head :: tail ->
    match f head with
    | Ok value ->
      let successes, errors = state
      foldResult f (value :: successes, errors) tail
    | Error _ ->
      let successes, errors = state
      foldResult f (successes, head :: errors) tail

let collectProduct (line: string) =
  line.Split(';')
  |> tryCatch (fun values ->
    {
      Name = values.[0]
      Price = Double.Parse(values.[1], CultureInfo.InvariantCulture)
      Quantity = Int32.Parse(values.[2])
    }
  )

let parseFile (fileList: string list) = foldResult collectProduct ([], []) fileList

let printResult (products, productsError) =
  printfn "Correct products:"
  products
  |> List.iter (fun el -> printfn "Name: %s | Price: %f | Quantity: %d" el.Name el.Price el.Quantity)
  printfn "Error products:"
  productsError
  |> List.iter (printfn "%s")

let runProgramm =
  tryCatch File.ReadAllLines
  >> Result.map Array.toList
  >> Result.bind parseFile
  >> Result.map printResult
  >> Result.mapError handleError
  >> ignore
runProgramm "ROP7/products_empty.txt"
runProgramm "ROP7/products.txt"
runProgramm "ROP7/products_error.txt"