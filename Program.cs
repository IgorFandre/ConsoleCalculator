void CheckForQuit(string? input) {
    if (input?.ToLower() == "q") {
        Console.Write("Goodbye!\n");
        Environment.Exit(0);
    }
}

Console.Write("= Console Calculator =\n");
Console.Write("Operations: '+', '-', '*', '/'\n");
Console.Write("Hint: Type '.' (dot) to separate decimal places.\n");
Console.Write("Hint 2: Type 'q' to quit.\n\n");

while (true) {
    Console.Write("Enter first number: ");
    string? input1 = Console.ReadLine();
    
    CheckForQuit(input1);
    
    if (!double.TryParse(input1, out double num1)) {
        Console.Write("Error: Invalid number. Try again.\n\n");
        continue;
    }
    
    Console.Write("Enter operator ('+', '-', '*', '/'): ");
    string? op = Console.ReadLine();
    
    CheckForQuit(op);
    
    if (op != "+" && op != "-" && op != "*" && op != "/") {
        Console.Write("Error: Invalid operator. Use '+', '-', '*', '/'.\n\n");
        continue;
    }
    
    Console.Write("Enter second number: ");
    string? input2 = Console.ReadLine();
    
    CheckForQuit(input2);
    
    if (!double.TryParse(input2, out double num2)) {
        Console.Write("Error: Invalid number. Try again.\n\n");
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
                Console.Write("Error: Cannot divide by zero.\n\n");
                validOperation = false;
            } else {
                result = num1 / num2;
            }
            break;
    }
    
    if (validOperation) {
        Console.Write($"Result: {num1} {op} {num2} = {result}\n\n");
    }
}

Console.Write("Goodbye!\n");
