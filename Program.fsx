// For more information see https://aka.ms/fsharp-console-apps
// Runs with "dotnet fsi Program.fsx"

let myComposition func1 func2 = 
    func1 >> func2

let sum x y= x + y

let square x:float = x*x


let addSquares =
    fun (x, y) -> (square x, square y)
    >> fun (a, b) -> sum a b

let result = addSquares (3.0,4.0)
printfn "%A" result

let squareHalf = myComposition square (fun x -> x / 2.0)

printfn "%A" (squareHalf 4)

let cubeOfsquare x =
    x |> square |> (fun y -> y*square(y))

printfn "%A" (cubeOfsquare(4))

let increment = fun x -> sum 1 x

printfn "%A" (increment 2)
