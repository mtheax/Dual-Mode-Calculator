using System;
using System.Collections.Generic;
using System.Globalization;

namespace Calc
{
    public class Parser
    {
        Dictionary<string,double> vars;
        public Parser(Dictionary<string,double> v){ vars=v; }

        static readonly Dictionary<string,int> prec = new()
        {
            ["+"] = 1, ["-"] = 1,
            ["*"] = 2, ["/"] = 2,
            ["^"] = 3
        };

        static readonly HashSet<string> funcs = new(){
            "sin","cos","tan","sqrt","abs","log",
            "neg",
            "perc",
            "inv", 
            "sqr" 
        };

        public List<string> ToRPN(string expr)
        {
            var output=new List<string>();
            var ops=new Stack<string>();
            var tokens=Tokenize(expr);

            foreach (var t in tokens)
            {
                if (double.TryParse(t, NumberStyles.Any, CultureInfo.InvariantCulture, out _)
                    || vars.ContainsKey(t))
                    output.Add(t);
                else if (funcs.Contains(t))
                    ops.Push(t);
                else if (prec.ContainsKey(t))
                {
                    while (ops.Count>0 &&
                           prec.ContainsKey(ops.Peek()) &&
                           ((t!="^" && prec[t] <= prec[ops.Peek()]) ||
                            (t=="^" && prec[t] < prec[ops.Peek()])))
                        output.Add(ops.Pop());
                    ops.Push(t);
                }
                else if (t=="(") ops.Push(t);
                else if (t==")")
                {
                    while (ops.Peek()!="(")
                        output.Add(ops.Pop());
                    ops.Pop();
                    if (ops.Count>0 && funcs.Contains(ops.Peek()))
                        output.Add(ops.Pop());
                }
            }
            while (ops.Count>0)
                output.Add(ops.Pop());
            return output;
        }

        public double EvalRPN(List<string> rpn)
        {
            var st=new Stack<double>();
            foreach (var t in rpn)
            {
                if (double.TryParse(t, NumberStyles.Any, CultureInfo.InvariantCulture, out double n))
                    st.Push(n);
                else if (vars.ContainsKey(t))
                    st.Push(vars[t]);
                else if (funcs.Contains(t))
                {
                    double a=st.Pop();
                    st.Push(t switch{
                        "sin"=>Math.Sin(a),
                        "cos"=>Math.Cos(a),
                        "tan"=>Math.Tan(a),
                        "sqrt"=>Math.Sqrt(a),
                        "abs"=>Math.Abs(a),
                        "log"=>Math.Log(a),
                        "neg"=>a * -1,
                        "perc"=>a / 100,
                        "inv"=>1 / a,
                        "sqr"=>Math.Pow(a, 2),
                        _=>throw new Exception("func")
                    });
                }
                else
                {
                    double b=st.Pop();
                    double a=st.Pop();
                    st.Push(t switch{
                        "+"=>a+b,
                        "-"=>a-b,
                        "*"=>a*b,
                        "/"=>a/b,
                        "^"=>Math.Pow(a,b),
                        _=>throw new Exception("op")
                    });
                }
            }
            return st.Pop();
        }

        static List<string> Tokenize(string expr)
        {
            var tokens=new List<string>();
            string cur="";

            void Flush(){ if(cur!=""){ tokens.Add(cur); cur=""; } }

            foreach(char c in expr.Replace(" ",""))
            {
                if(char.IsLetter(c) || char.IsDigit(c) || c=='.')
                    cur+=c;
                else
                {
                    Flush();
                    tokens.Add(c.ToString());
                }
            }
            Flush();

            
            for (int i = 0; i < tokens.Count; i++)
            {
                if (tokens[i].Equals("1/x"))
                {
                    tokens[i] = "inv"; 
                }
                
                else if (tokens[i].Equals("x²"))
                {
                    tokens[i] = "^2"; 
                }
                else if (tokens[i].Equals("±"))
                {
                    tokens[i] = "neg";
                }
            }

            return tokens;
        }
    }
}