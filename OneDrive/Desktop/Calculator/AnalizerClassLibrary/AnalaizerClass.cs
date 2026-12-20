using CalcClassBr;
using ErrorLibrary;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalaizerClassLibrary
{
    public static class AnalaizerClass
    {
        private const char SYMBOL_CLOSE_BRACKET = ')';
        private const char SYMBOL_OPEN_BRACKET = '(';
        private const char SYMBOL_OPERATOR_ADD = '+';
        private const char SYMBOL_OPERATOR_SUB = '-';
        private const char SYMBOL_OPERATOR_DIV = '/';
        private const char SYMBOL_OPERATOR_MUL = '*';
        private const string SYMBOL_OPERATOR_MOD = "mod";
        private const char SYMBOL_UNARY_PLUS = 'p';
        private const char SYMBOL_UNARY_MINUS = 'm';

        private static readonly char[] _operators = new char[]
        {
            SYMBOL_OPERATOR_ADD,
            SYMBOL_OPERATOR_SUB,
            SYMBOL_OPERATOR_MUL,
            SYMBOL_OPERATOR_DIV
        };

        private static readonly char[] _unary_operators = new char[]
        {
            SYMBOL_UNARY_MINUS,
            SYMBOL_UNARY_PLUS
        };

        private static readonly char[] _brackets = new char[]
        {
            SYMBOL_OPEN_BRACKET,
            SYMBOL_CLOSE_BRACKET
        };

        /// <summary>
        /// Максимальна глибина вкладеності дужок (4.3.2)
        /// </summary>
        private const int MAX_DEPTH_BRACKET = 3;

        /// <summary>
        /// Максимальна довжина виразу в символах (4.3.7)
        /// </summary>
        private const int MAX_LENGHT_EXPRESSION = 65535;

        /// <summary>
        /// Максимальна сумарна кількість операторів та чисел (4.3.1)
        /// </summary>
        private const int MAX_COUNT_OPERANDS = 30;

        /// <summary>
        /// Позиція виразу, на якій знайдена синтаксична помилка
        /// </summary>
        private static int erposition = 0;

        /// <summary>
        /// Вхідний вираз
        /// </summary>
        public static string expression = "";

        /// <summary>
        /// Показує, чи є необхідність у виведенні повідомлень про помилки.
        /// У разі консольного запуску програми це значення - false.
        /// </summary>
        public static bool ShowMessage = false;

        private static string RemoveAllWhitespace(string input)
        {
            if (string.IsNullOrEmpty(input))
                return "";

            StringBuilder sb = new StringBuilder(input.Length);
            for (int i = 0; i < input.Length; i++)
            {
                if (!char.IsWhiteSpace(input[i]))
                    sb.Append(input[i]);
            }
            return sb.ToString();
        }

        /// <summary>
        /// Перевірка коректності структури в дужках вхідного виразу (глибина не більше 3)
        /// </summary>
        public static bool CheckCurrency()
        {
            erposition = 0;
            string expr = RemoveAllWhitespace(expression ?? "");
            Stack<int> openBracket = new Stack<int>();

            for (int i = 0; i < expr.Length; i++)
            {
                if (expr[i] == SYMBOL_OPEN_BRACKET)
                {
                    openBracket.Push(i);

                    if (openBracket.Count > MAX_DEPTH_BRACKET)
                    {
                        erposition = i;
                        return false;
                    }
                }
                else if (expr[i] == SYMBOL_CLOSE_BRACKET)
                {
                    if (openBracket.Count == 0)
                    {
                        erposition = i;
                        return false;
                    }
                    else
                    {
                        openBracket.Pop();
                    }
                }
            }

            if (openBracket.Count > 0)
            {
                erposition = openBracket.Peek();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Перевіряє та нормалізує вхідний вираз.
        /// Повертає нормалізований рядок або рядок помилки, що починається з '&'.
        /// </summary>
        public static string Format()
        {
            string raw = expression ?? "";
            if (raw.Length > MAX_LENGHT_EXPRESSION)
                return "&" + ErrorsExpression.ERROR_07;

            string compact = RemoveAllWhitespace(raw);
            if (compact.Length > MAX_LENGHT_EXPRESSION)
                return "&" + ErrorsExpression.ERROR_07;

            if (compact == "")
                return "";

            List<string> tokens;
            try
            {
                tokens = Separate(compact).ToList();
            }
            catch
            {
                return "&" + ErrorsExpression.ERROR_02;
            }

            int operandsAndOperatorsCount = 0;

            for (int i = 0; i < tokens.Count; i++)
            {
                string tok = tokens[i];
                bool isNumber = tok.All(char.IsDigit);
                bool isMod = string.Equals(tok, SYMBOL_OPERATOR_MOD, StringComparison.OrdinalIgnoreCase);
                bool isSingleOp = tok.Length == 1 &&
                                  (_operators.Contains(tok[0]) ||
                                   _unary_operators.Contains(tok[0]) ||
                                   _brackets.Contains(tok[0]));

                if (!isNumber && !isMod && !isSingleOp)
                {
                    int errPos = compact.IndexOf(tok);
                    return "&" + ErrorsExpression.GetFullStringError(ErrorsExpression.ERROR_02, errPos < 0 ? 0 : errPos);
                }

                if (isNumber || isMod || (tok.Length == 1 && (_operators.Contains(tok[0]) || _unary_operators.Contains(tok[0]))))
                {
                    operandsAndOperatorsCount++;
                    if (operandsAndOperatorsCount > MAX_COUNT_OPERANDS)
                        return "&" + ErrorsExpression.ERROR_08;
                }
            }

            string first = tokens[0];
            bool validStart = first.All(char.IsDigit) ||
                              first == SYMBOL_OPEN_BRACKET.ToString() ||
                              first == SYMBOL_UNARY_MINUS.ToString() ||
                              first == SYMBOL_UNARY_PLUS.ToString();
            if (!validStart)
                return "&" + ErrorsExpression.ERROR_03;

            string last = tokens[tokens.Count - 1];
            bool validEnd = last.All(char.IsDigit) || last == SYMBOL_CLOSE_BRACKET.ToString();
            if (!validEnd)
                return "&" + ErrorsExpression.ERROR_05;

            for (int i = 0; i < tokens.Count; i++)
            {
                string curr = tokens[i];
                bool currIsNum = curr.All(char.IsDigit);
                bool currIsBinOp = (curr.Length == 1 && _operators.Contains(curr[0])) ||
                                   string.Equals(curr, SYMBOL_OPERATOR_MOD, StringComparison.OrdinalIgnoreCase);
                bool currIsUnOp = curr.Length == 1 && _unary_operators.Contains(curr[0]);

                if (i < tokens.Count - 1)
                {
                    string next = tokens[i + 1];
                    bool nextIsNum = next.All(char.IsDigit);
                    bool nextIsBinOp = (next.Length == 1 && _operators.Contains(next[0])) ||
                                       string.Equals(next, SYMBOL_OPERATOR_MOD, StringComparison.OrdinalIgnoreCase);
                    bool nextIsUnOp = next.Length == 1 && _unary_operators.Contains(next[0]);

                    if (currIsNum && (next == SYMBOL_OPEN_BRACKET.ToString() || nextIsUnOp))
                        return "&" + ErrorsExpression.GetFullStringError(ErrorsExpression.ERROR_01, i + 1);

                    if (currIsBinOp)
                    {
                        if (nextIsBinOp)
                            return "&" + ErrorsExpression.GetFullStringError(ErrorsExpression.ERROR_04, i + 1);

                        if (!nextIsNum && next != SYMBOL_OPEN_BRACKET.ToString() && !nextIsUnOp)
                            return "&" + ErrorsExpression.GetFullStringError(ErrorsExpression.ERROR_03, i + 1);
                    }

                    if (curr == SYMBOL_OPEN_BRACKET.ToString())
                    {
                        if (next == SYMBOL_CLOSE_BRACKET.ToString() || nextIsBinOp)
                            return "&" + ErrorsExpression.GetFullStringError(ErrorsExpression.ERROR_03, i + 1);
                    }

                    if (curr == SYMBOL_CLOSE_BRACKET.ToString())
                    {
                        if (!nextIsBinOp && next != SYMBOL_CLOSE_BRACKET.ToString())
                            return "&" + ErrorsExpression.GetFullStringError(ErrorsExpression.ERROR_03, i + 1);
                    }

                    if (currIsUnOp)
                    {
                        if (next == SYMBOL_CLOSE_BRACKET.ToString() || nextIsBinOp || nextIsUnOp)
                            return "&" + ErrorsExpression.GetFullStringError(ErrorsExpression.ERROR_03, i + 1);
                    }
                }
                else if (currIsUnOp)
                {
                    return "&" + ErrorsExpression.ERROR_05;
                }
            }

            expression = string.Join(" ", tokens);
            return expression;
        }

        /// <summary>
        /// Визначає, чи є рядок оператором або дужкою
        /// </summary>
        private static bool IsOperator(string s)
        {
            if (string.IsNullOrEmpty(s))
                return false;

            if (string.Equals(s, SYMBOL_OPERATOR_MOD, StringComparison.OrdinalIgnoreCase))
                return true;

            if (s.Length == 1)
            {
                char c = s[0];
                if (_operators.Contains(c) || _brackets.Contains(c) || _unary_operators.Contains(c))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Визначає, чи є символ роздільником (будь-який пробільний символ)
        /// </summary>
        private static bool IsDelimeter(char c)
        {
            return char.IsWhiteSpace(c);
        }

        /// <summary>
        /// Повертає пріоритет оператора
        /// </summary>
        private static byte GetPriority(string s)
        {
            switch (s.ToLowerInvariant())
            {
                case "(":
                case ")":
                    return 0;
                case "+":
                case "-":
                    return 1;
                case "*":
                case "/":
                    return 2;
                case "mod":
                    return 3;
                case "m":
                case "p":
                    return 4;
                default:
                    return 5;
            }
        }

        /// <summary>
        /// Розбиває вхідний рядок на токени (числа, 'mod', оператори та дужки), ігноруючи пробіли
        /// </summary>
        public static IEnumerable<string> Separate(string input)
        {
            if (string.IsNullOrEmpty(input))
                yield break;

            int pos = 0;
            while (pos < input.Length)
            {
                if (char.IsWhiteSpace(input[pos]))
                {
                    pos++;
                    continue;
                }

                char ch = input[pos];
                string s = ch.ToString();

                if (char.IsDigit(ch))
                {
                    int i = pos + 1;
                    while (i < input.Length && char.IsDigit(input[i]))
                    {
                        s += input[i];
                        i++;
                    }
                }
                else if (char.IsLetter(ch))
                {
                    if (ch != SYMBOL_UNARY_MINUS && ch != SYMBOL_UNARY_PLUS)
                    {
                        int i = pos + 1;
                        while (i < input.Length && char.IsLetter(input[i]))
                        {
                            s += input[i];
                            i++;
                        }
                    }
                }

                yield return s;
                pos += s.Length;
            }
        }

        /// <summary>
        /// Формує масив токенів у зворотному польському записі (RPN)
        /// </summary>
        public static ArrayList CreateStack()
        {
            ArrayList result = new ArrayList();
            Stack<string> stack = new Stack<string>();

            foreach (string rawToken in Separate(expression))
            {
                string c = string.Equals(rawToken, SYMBOL_OPERATOR_MOD, StringComparison.OrdinalIgnoreCase)
                    ? SYMBOL_OPERATOR_MOD
                    : rawToken;

                if (IsOperator(c))
                {
                    if (c == SYMBOL_OPEN_BRACKET.ToString())
                    {
                        stack.Push(c);
                    }
                    else if (c == SYMBOL_CLOSE_BRACKET.ToString())
                    {
                        while (stack.Count > 0 && stack.Peek() != SYMBOL_OPEN_BRACKET.ToString())
                        {
                            result.Add(stack.Pop());
                        }
                        if (stack.Count > 0 && stack.Peek() == SYMBOL_OPEN_BRACKET.ToString())
                        {
                            stack.Pop();
                        }
                    }
                    else
                    {
                        while (stack.Count > 0 &&
                               stack.Peek() != SYMBOL_OPEN_BRACKET.ToString() &&
                               GetPriority(c) <= GetPriority(stack.Peek()))
                        {
                            result.Add(stack.Pop());
                        }
                        stack.Push(c);
                    }
                }
                else
                {
                    result.Add(c);
                }
            }

            while (stack.Count > 0)
            {
                string top = stack.Pop();
                if (top != SYMBOL_OPEN_BRACKET.ToString())
                    result.Add(top);
            }

            return result;
        }

        /// <summary>
        /// Обчислення зворотнього польського запису
        /// </summary>
        public static string RunEstimate()
        {
            Stack<string> stack = new Stack<string>();
            Queue<string> queue = new Queue<string>();
            foreach (var item in CreateStack())
            {
                queue.Enqueue((string)item);
            }

            if (queue.Count == 0)
                return "";

            if (queue.Count > MAX_COUNT_OPERANDS)
                return "&" + ErrorsExpression.ERROR_08;

            if (queue.Count == 1)
                return queue.Dequeue();

            while (queue.Count > 0)
            {
                string str = queue.Dequeue();

                if (!IsOperator(str))
                {
                    stack.Push(str);
                }
                else
                {
                    long res = 0;
                    try
                    {
                        switch (str.ToLowerInvariant())
                        {
                            case "+":
                                {
                                    long b = Convert.ToInt64(stack.Pop());
                                    long a = Convert.ToInt64(stack.Pop());
                                    res = CalcClass.Add(a, b);
                                    break;
                                }
                            case "-":
                                {
                                    long b = Convert.ToInt64(stack.Pop());
                                    long a = Convert.ToInt64(stack.Pop());
                                    res = CalcClass.Sub(a, b);
                                    break;
                                }
                            case "*":
                                {
                                    long b = Convert.ToInt64(stack.Pop());
                                    long a = Convert.ToInt64(stack.Pop());
                                    res = CalcClass.Mult(a, b);
                                    break;
                                }
                            case "/":
                                {
                                    long b = Convert.ToInt64(stack.Pop());
                                    long a = Convert.ToInt64(stack.Pop());
                                    res = CalcClass.Div(a, b);
                                    break;
                                }
                            case "mod":
                                {
                                    long b = Convert.ToInt64(stack.Pop());
                                    long a = Convert.ToInt64(stack.Pop());
                                    res = CalcClass.Mod(a, b);
                                    break;
                                }
                            case "m":
                                {
                                    long a = Convert.ToInt64(stack.Pop());
                                    res = CalcClass.IABS(a);
                                    break;
                                }
                            case "p":
                                {
                                    long a = Convert.ToInt64(stack.Pop());
                                    res = CalcClass.ABS(a);
                                    break;
                                }
                        }
                    }
                    catch
                    {
                        return "&" + CalcClass.lastError;
                    }

                    stack.Push(res.ToString());
                }
            }

            return stack.Count > 0 ? stack.Pop() : "";
        }

        /// <summary>
        /// Замінює унарні '+' та '-' на 'p' та 'm', зберігаючи пропуски
        /// </summary>
        public static string ReplaceUnaryPlusMinus(string input)
        {
            if (string.IsNullOrEmpty(input))
                return "";

            char[] chars = input.ToCharArray();

            for (int i = 0; i < chars.Length; i++)
            {
                char current = chars[i];
                if (current != SYMBOL_OPERATOR_ADD && current != SYMBOL_OPERATOR_SUB)
                    continue;

                int prevIdx = i - 1;
                while (prevIdx >= 0 && char.IsWhiteSpace(chars[prevIdx]))
                    prevIdx--;

                int nextIdx = i + 1;
                while (nextIdx < chars.Length && char.IsWhiteSpace(chars[nextIdx]))
                    nextIdx++;

                bool hasValidNext = nextIdx < chars.Length &&
                                    (chars[nextIdx] == SYMBOL_OPEN_BRACKET ||
                                     char.IsDigit(chars[nextIdx]) ||
                                     chars[nextIdx] == SYMBOL_UNARY_MINUS ||
                                     chars[nextIdx] == SYMBOL_UNARY_PLUS);

                bool isUnaryPosition = prevIdx < 0 ||
                                       chars[prevIdx] == SYMBOL_OPEN_BRACKET ||
                                       _operators.Contains(chars[prevIdx]) ||
                                       _unary_operators.Contains(chars[prevIdx]) ||
                                       (prevIdx >= 2 &&
                                        string.Equals(new string(chars, prevIdx - 2, 3), SYMBOL_OPERATOR_MOD, StringComparison.OrdinalIgnoreCase));

                if (hasValidNext && isUnaryPosition)
                {
                    chars[i] = current == SYMBOL_OPERATOR_ADD ? SYMBOL_UNARY_PLUS : SYMBOL_UNARY_MINUS;
                }
            }

            return new string(chars);
        }

        /// <summary>
        /// Організовує перевірку та обчислення виразу
        /// </summary>
        public static string Estimate()
        {
            if (!CheckCurrency())
                return "&" + ErrorsExpression.GetFullStringError(ErrorsExpression.ERROR_01, erposition);

            expression = ReplaceUnaryPlusMinus(expression);

            string format = Format();

            if (format == "") return "";

            if (format.StartsWith("&"))
                return format;

            return RunEstimate();
        }
    }
}