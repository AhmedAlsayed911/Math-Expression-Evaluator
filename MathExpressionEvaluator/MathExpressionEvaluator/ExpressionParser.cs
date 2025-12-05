using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathExpressionEvaluator.MathExpressionEvaluator
{
    public static class ExpressionParser
    {
        private const string MathSympols = "+*/%^"; 
        public static MathExpression Parse(string input)
        {
            input = input.Trim();
            var expr = new MathExpression();
            string token = "";
            bool leftSideInitialized = false;

            for(var i = 0; i < input.Length; i++)
            {
                var CurrentChar = input[i];
                if(char.IsDigit(CurrentChar))
                {
                    token += CurrentChar;
                    if (i == (input.Length - 1) && leftSideInitialized)
                    {
                        expr.RightSideOperand = double.Parse(token);
                        break;
                    }
                }
                else if(MathSympols.Contains(CurrentChar))
                {
                    if(!leftSideInitialized)
                    {
                        expr.LeftSideOperand = double.Parse(token);
                        leftSideInitialized = true;                        
                    }
                    expr.Operation = ParseMathOperation(CurrentChar.ToString());
                        token = "";
                }
                 //x -- 5
                else if(CurrentChar == '-' && i > 0)
                {
                    if(expr.Operation == MathOperation.None)
                    {
                        expr.Operation = MathOperation.Subtraction;
                        expr.LeftSideOperand = double.Parse(token);
                        leftSideInitialized = true;
                        token = "";
                    }
                    else 
                        token += CurrentChar;
                }
                else if(char.IsLetter(CurrentChar))
                {
                    token += CurrentChar;
                    leftSideInitialized = true;                  
                }
                else if(CurrentChar == ' ')
                {
                    if(!leftSideInitialized)
                    {
                        expr.LeftSideOperand = double.Parse(token);
                        leftSideInitialized = true;
                        token = "";
                    }
                    else if(expr.Operation == MathOperation.None)
                    {
                        expr.Operation = ParseMathOperation(token);
                        token = "";
                    }
                }
                else
                    token += CurrentChar;
            }

            return expr;
        }
        private static MathOperation ParseMathOperation(string token)
        {
            switch (token.ToLower())
            {
                case "+":
                    return MathOperation.Addition;
                case "*":
                    return MathOperation.Multiplication;     
                case "/":
                    return MathOperation.Division;
                case "%":
                case "mod":
                    return MathOperation.Modelus;
                case "pow":
                case "^":
                    return MathOperation.Power;
                case "sin":
                    return MathOperation.Sin;
                case "cos":
                    return MathOperation.Cos;
                case "tan": 
                    return MathOperation.Tan;
                default:
                    return MathOperation.None;


            }
                
        }
    }
}
