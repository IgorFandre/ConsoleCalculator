void CheckForQuit(string? input) {
    if (input?.ToLower() == "q") {
        Console.WriteLine("Goodbye!");
        Environment.Exit(0);
    }
}

Console.WriteLine("= Console Calculator =");
Console.WriteLine("Operations: '+', '-', '*', '/'");
Console.WriteLine("Hint: Type '.' (dot) to separate decimal places.");
Console.WriteLine("Hint 2: Type 'q' to quit." + Environment.NewLine);

while (true) {
    Console.Write("Enter first number: ");
    string? input1 = Console.ReadLine();
    
    CheckForQuit(input1);
    
    if (!double.TryParse(input1, out double num1)) {
        Console.WriteLine("Error: Invalid number. Try again." + Environment.NewLine);
        continue;
    }
    
    Console.Write("Enter operator ('+', '-', '*', '/'): ");
    string? op = Console.ReadLine();
    
    CheckForQuit(op);
    
    if (op != "+" && op != "-" && op != "*" && op != "/") {
        Console.WriteLine("Error: Invalid operator. Use '+', '-', '*', '/'." + Environment.NewLine);
        continue;
    }
    
    Console.Write("Enter second number: ");
    string? input2 = Console.ReadLine();
    
    CheckForQuit(input2);
    
    if (!double.TryParse(input2, out double num2)) {
        Console.WriteLine("Error: Invalid number. Try again." + Environment.NewLine);
        continue;
    }
    
    double result = 0;
    bool validOperation = true;
    
    switch (op) {
        case "+":
            result = num1 + num2;
            break;
        case "-":
            result = num1 - num2;
            break;
        case "*":
            result = num1 * num2;
            break;
        case "/":
            if (num2 == 0) {
                Console.WriteLine("Error: Cannot divide by zero." + Environment.NewLine);
                validOperation = false;
            } else {
                result = num1 / num2;
            }
            break;
    }
    
    if (validOperation) {
        Console.WriteLine($"Result: {num1} {op} {num2} = {result}" + Environment.NewLine);
    }
}

Console.WriteLine("Goodbye!");
