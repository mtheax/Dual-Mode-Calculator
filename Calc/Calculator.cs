
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Calc
{
    public class Calculator
    {
        public Dictionary<string,double> Vars { get; } = new();
        public List<string> History { get; } = new();

        public double Process(string input)
        {
            if (input.Contains("="))
            {
                var parts = input.Split('=');
                string name = parts[0].Trim();
                double val = Eval(parts[1].Trim());
                Vars[name] = val;
                History.Add($"{name} = {val}");
                return val;
            }
            else
            {
                double ans = Eval(input);
                History.Add($"{input} = {ans}");
                return ans;
            }
        }

        public void SaveHistory(string path)
        {
            File.WriteAllLines(path, History);
        }

        double Eval(string expr)
        {
            var parser = new Parser(Vars);
            var rpn = parser.ToRPN(expr);
            return parser.EvalRPN(rpn);
        }
    }
}
