module ArithmeticModule

open System
open System.Globalization

let private parseNumber (value: string) =
    if isNull value then
        Error "Input cannot be null."
    else
        match Double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture) with
        | true, number when Double.IsNaN(number) || Double.IsInfinity(number) ->
            Error "Input must be a finite number."
        | true, number when number < 0.0 ->
            Error "Negative numbers are not allowed."
        | true, number ->
            Ok number
        | false, _ ->
            Error "Input must be a valid number."

let add (left: string) (right: string) =
    match parseNumber left, parseNumber right with
    | Ok first, Ok second -> Ok (first + second)
    | Error message, _ -> Error message
    | _, Error message -> Error message

let subtract (left: string) (right: string) =
    match parseNumber left, parseNumber right with
    | Ok first, Ok second -> Ok (first - second)
    | Error message, _ -> Error message
    | _, Error message -> Error message

let multiply (left: string) (right: string) =
    match parseNumber left, parseNumber right with
    | Ok first, Ok second -> Ok (first * second)
    | Error message, _ -> Error message
    | _, Error message -> Error message

let divide (left: string) (right: string) =
    match parseNumber left, parseNumber right with
    | Ok _, Ok 0.0 -> Error "Cannot divide by zero."
    | Ok first, Ok second -> Ok (first / second)
    | Error message, _ -> Error message
    | _, Error message -> Error message
