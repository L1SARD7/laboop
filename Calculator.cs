using Antlr4.Runtime;
using System;

namespace LabCalculatorApp
{
    public static class Calculator
    {
        /// <summary>
        /// Парсить expression і повертає object (double або bool)
        /// </summary>
        public static object Evaluate(string expression)
        {
            var inputStream = new AntlrInputStream(expression);
            var lexer = new LabCalculatorLexer(inputStream);
            lexer.RemoveErrorListeners(); // щоби отримувати наші винятки, але поки залишимо стандартні
            var tokens = new CommonTokenStream(lexer);
            var parser = new LabCalculatorParser(tokens);
            parser.RemoveErrorListeners();

            var tree = parser.compileUnit();
            var visitor = new LabCalculatorVisitor();
            return visitor.Visit(tree);
        }
    }
}
