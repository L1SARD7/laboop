using System;
using System.Collections.Generic;
using System.Linq;

namespace LabCalculatorApp
{
    // Ми використовуємо object як тип повернення: подвійка (double) для чисел і bool для логіки
    public class LabCalculatorVisitor : LabCalculatorBaseVisitor<object>
    {
        // Таблиця ідентифікаторів (якщо треба — тут можна додати значення клітинок, наразі порожня)
        private Dictionary<string, double> table = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            // За прикладом: якщо хочете підставити значення в клітинки, додайте сюди "A1" : 5.0
        };

        public override object VisitCompileUnit(LabCalculatorParser.CompileUnitContext context)
        {
            return Visit(context.expression());
        }

        public override object VisitNumberExpr(LabCalculatorParser.NumberExprContext context)
        {
            var txt = context.GetText();
            if (double.TryParse(txt, out double val))
                return val;
            return 0.0;
        }

        public override object VisitIdentifierExpr(LabCalculatorParser.IdentifierExprContext context)
        {
            var id = context.GetText();
            if (table.TryGetValue(id, out double v))
                return v;
            // якщо ідентифікатор не знайдено — повертаємо 0.0
            return 0.0;
        }

        public override object VisitParenthesizedExpr(LabCalculatorParser.ParenthesizedExprContext context)
        {
            return Visit(context.expression());
        }

        public override object VisitExponentialExpr(LabCalculatorParser.ExponentialExprContext context)
        {
            var left = ToNumber(Visit(context.expression(0)));
            var right = ToNumber(Visit(context.expression(1)));
            return Math.Pow(left, right);
        }

        public override object VisitMultiplicativeExpr(LabCalculatorParser.MultiplicativeExprContext context)
        {
            var left = ToNumber(Visit(context.expression(0)));
            var right = ToNumber(Visit(context.expression(1)));
            if (context.op.Type == LabCalculatorLexer.MULTIPLY)
                return left * right;
            else
                return left / right;
        }

        public override object VisitAdditiveExpr(LabCalculatorParser.AdditiveExprContext context)
        {
            var left = ToNumber(Visit(context.expression(0)));
            var right = ToNumber(Visit(context.expression(1)));
            if (context.op.Type == LabCalculatorLexer.ADD)
                return left + right;
            else
                return left - right;
        }

        public override object VisitNotExpr(LabCalculatorParser.NotExprContext context)
        {
            var operand = Visit(context.expression());
            var b = ToBool(operand);
            return !b;
        }

        public override object VisitComparisonExpr(LabCalculatorParser.ComparisonExprContext context)
        {
            var leftObj = Visit(context.expression(0));
            var rightObj = Visit(context.expression(1));

            // Порівнюємо чисельно (double)
            var left = ToNumber(leftObj);
            var right = ToNumber(rightObj);

            var t = context.comp.Type;
            if (t == LabCalculatorLexer.EQ) return left == right;
            if (t == LabCalculatorLexer.LT) return left < right;
            if (t == LabCalculatorLexer.GT) return left > right;
            if (t == LabCalculatorLexer.LE) return left <= right;
            if (t == LabCalculatorLexer.GE) return left >= right;
            if (t == LabCalculatorLexer.NEQ) return left != right;

            return false;
        }

        public override object VisitFunctionCallExpr(LabCalculatorParser.FunctionCallExprContext context)
        {
            var funcName = context.functionCall().IDENTIFIER().GetText().ToLowerInvariant();
            var args = new List<object>();
            var list = context.functionCall().exprList();
            if (list != null)
            {
                foreach (var expr in list.expression())
                    args.Add(Visit(expr));
            }

            // Реалізуємо mmax та mmin (варіативні)
            if (funcName == "mmax")
            {
                var nums = args.Select(a => ToNumber(a));
                return nums.Max();
            }
            else if (funcName == "mmin")
            {
                var nums = args.Select(a => ToNumber(a));
                return nums.Min();
            }
            // Для сумісності: max(x,y) або min(x,y)
            else if (funcName == "max" && args.Count >= 1)
            {
                return args.Select(a => ToNumber(a)).Max();
            }
            else if (funcName == "min" && args.Count >= 1)
            {
                return args.Select(a => ToNumber(a)).Min();
            }

            // Невідома функція -> повертаємо 0
            return 0.0;
        }

        // --- допоміжні методи ---
        private double ToNumber(object obj)
        {
            if (obj is double d) return d;
            if (obj is int i) return i;
            if (obj is bool b) return b ? 1.0 : 0.0;
            if (obj is string s && double.TryParse(s, out double val)) return val;
            return 0.0;
        }

        private bool ToBool(object obj)
        {
            if (obj is bool b) return b;
            if (obj is double d) return Math.Abs(d) > Double.Epsilon;
            if (obj is string s && bool.TryParse(s, out bool bv)) return bv;
            return false;
        }
    }
}
