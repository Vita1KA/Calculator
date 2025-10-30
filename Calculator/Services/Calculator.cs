using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace CalculatorApp
{
    public class Calculator
    {
        private static readonly HashSet<char> Operators = new() { '+', '-', '*', '/', '^' };

        public double Calculate(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                throw new Exception("Сannot be empty.");

            string expr = expression.Replace(',', '.').Replace(" ", "");
            expr = AddImplicitMultiplication(expr);

            List<string> tokens = Tokenize(expr);
            Queue<string> postfix = ConvertToPostfix(tokens);
            return EvaluatePostfix(postfix);
        }

        private string AddImplicitMultiplication(string expr)
        {
            StringBuilder sb = new();
            for (int i = 0; i < expr.Length; i++)
            {
                sb.Append(expr[i]);
                if (i < expr.Length - 1)
                {
                    char cur = expr[i];
                    char next = expr[i + 1];
                    if ((char.IsDigit(cur) || cur == ')') && (next == '('))
                        sb.Append('*');
                }
            }
            return sb.ToString();
        }

        private List<string> Tokenize(string expr)
        {
            List<string> tokens = new();
            StringBuilder number = new();
            bool prevIsOperatorOrLeftParen = true;

            for (int i = 0; i < expr.Length; i++)
            {
                char c = expr[i];

                if (char.IsDigit(c) || c == '.')
                {
                    number.Append(c);
                    prevIsOperatorOrLeftParen = false;
                    continue;
                }

                if (number.Length > 0)
                {
                    tokens.Add(number.ToString());
                    number.Clear();
                }

                if (Operators.Contains(c))
                {
                    if (prevIsOperatorOrLeftParen)
                    {
                        if (c == '+' || c == '-') tokens.Add(c == '+' ? "u+" : "u-");
                        else throw new Exception($"Operator '{c}' is not complied.");
                    }
                    else
                    {
                        tokens.Add(c.ToString());
                        prevIsOperatorOrLeftParen = true;
                    }
                }
                else if (c == '(')
                {
                    tokens.Add(c.ToString());
                    prevIsOperatorOrLeftParen = true;
                }
                else if (c == ')')
                {
                    tokens.Add(c.ToString());
                    prevIsOperatorOrLeftParen = false;
                }
                else
                {
                    throw new Exception($"Invalid character '{c}' in expression.");
                }

                if (tokens.Count >= 2)
                {
                    string prev = tokens[tokens.Count - 2];
                    string curr = tokens[tokens.Count - 1];
                }
            }

            if (number.Length > 0)
                tokens.Add(number.ToString());

            return tokens;
        }

        private Queue<string> ConvertToPostfix(List<string> tokens)
        {
            Stack<string> stack = new();
            Queue<string> output = new();

            foreach (var token in tokens)
            {
                if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
                    output.Enqueue(token);
                else if (token == "u+" || token == "u-")
                    stack.Push(token);
                else if (Operators.Contains(token[0]))
                {
                    while (stack.Count > 0 && IsOperator(stack.Peek()) &&
                           (GetPrecedence(stack.Peek()) > GetPrecedence(token) ||
                            (GetPrecedence(stack.Peek()) == GetPrecedence(token) && token != "^")))
                        output.Enqueue(stack.Pop());
                    stack.Push(token);
                }
                else if (token == "(")
                    stack.Push(token);
                else if (token == ")")
                {
                    while (stack.Count > 0 && stack.Peek() != "(")
                        output.Enqueue(stack.Pop());

                    if (stack.Count == 0)
                        throw new Exception("Parentheses mistake.");
                    stack.Pop();
                }
                else
                {
                    throw new Exception($"Invalid token '{token}'");
                }
            }

            while (stack.Count > 0)
            {
                string op = stack.Pop();
                if (op == "(" || op == ")")
                    throw new Exception("Parentheses mistake.");
                output.Enqueue(op);
            }

            return output;
        }

        private double EvaluatePostfix(Queue<string> tokens)
        {
            Stack<double> stack = new();

            while (tokens.Count > 0)
            {
                string token = tokens.Dequeue();

                if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double num))
                    stack.Push(num);
                else if (token == "u+")
                {
                    if (stack.Count < 1) throw new Exception("Invalid expression format.");
                    stack.Push(+stack.Pop());
                }
                else if (token == "u-")
                {
                    if (stack.Count < 1) throw new Exception("Invalid expression format.");
                    stack.Push(-stack.Pop());
                }
                else if (Operators.Contains(token[0]))
                {
                    if (stack.Count < 2) throw new Exception("Invalid expression format.");
                    double b = stack.Pop();
                    double a = stack.Pop();
                    stack.Push(ApplyOperator(a, b, token[0]));
                }
                else
                    throw new Exception("Invalid token in expression.");
            }

            if (stack.Count != 1)
                throw new Exception("Invalid expression format.");

            return stack.Pop();
        }

        private bool IsBinaryOperator(string token) =>
            token.Length == 1 && Operators.Contains(token[0]);

        private bool IsOperator(string token) => token == "u+" || token == "u-" || IsBinaryOperator(token);

        private int GetPrecedence(string token) => token switch
        {
            "u+" or "u-" => 4,
            "^" => 3,
            "*" or "/" => 2,
            "+" or "-" => 1,
            _ => 0
        };

        private double ApplyOperator(double a, double b, char op) => op switch
        {
            '+' => a + b,
            '-' => a - b,
            '*' => a * b,
            '/' => b == 0 ? throw new DivideByZeroException("Division by zero.") : a / b,
            '^' => Math.Pow(a, b),
            _ => throw new Exception($"Unknown operator {op}")
        };
    }
}
