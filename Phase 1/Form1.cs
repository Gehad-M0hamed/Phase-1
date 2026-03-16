using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;


namespace Phase_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {


            string inputString = textBox1.Text;
            string keywords = @"\b(int|float|string|read|write|repeat|until|if|elseif|else|then|return|endl|main)\b";


            string numbers = @"\b[0-9]+(\.[0-9]+)?\b";
            string strings = "\"[^\"]*\"";
            string comments = @"/\.?\*/";

            string functionCall = @"\b[a-zA-Z][a-zA-Z0-9]\s\(([^)]*)\)";
            string identifiers = @"\b[a-zA-Z][a-zA-Z0-9]*\b";


            string operators = @":=|[+\-*/<>=]|<>|&&|\|\|";
            string symbols = @"[(),;{}]";

            string masterPattern = $"{comments}|{strings}|{keywords}|{functionCall}|{numbers}|{operators}|{symbols}|{identifiers}";

            DataTable dt = new DataTable();
            dt.Columns.Add("Lexeme");
            dt.Columns.Add("Token Type");


            MatchCollection matches = Regex.Matches(inputString, masterPattern);

            foreach (Match m in matches)
            {
                string lex = m.Value;
                string type = "";

                if (Regex.IsMatch(lex, comments))
                    type = "Comment";
                else if (Regex.IsMatch(lex, strings))
                    type = "String";
                else if (Regex.IsMatch(lex, keywords))
                    type = "Reserved Keyword";
                else if (Regex.IsMatch(lex, functionCall))
                    type = "Function Call";
                else if (Regex.IsMatch(lex, numbers))
                    type = "Number";
                else if (lex == ":=")
                    type = "Assignment_Operator";
                else if (lex == "+" || lex == "-" || lex == "*" || lex == "/")
                    type = "Arithmetic Operator";
                else if (lex == "<" || lex == ">" || lex == "=" || lex == "<>")
                    type = "Condition Operator";
                else if (lex == "&&" || lex == "||")
                    type = "Boolean Operator";
                else if (Regex.IsMatch(lex, identifiers))
                    type = "Identifier";
                else if (lex == "(") type = "Left Parenthesis";
                else if (lex == ")") type = "Right Parenthesis";
                else if (lex == "{") type = "Left Brace";
                else if (lex == "}") type = "Right Brace";
                else if (lex == ",") type = "Comma";
                else if (lex == ";") type = "Semicolon";
                else type = "Unknown";

                dt.Rows.Add(lex, type);
            }

            dataGridView1.DataSource = dt;
        }

        
    }

}

