/*U4-5. Nelyginis simbolių skaičius
Tekstiniame faile pateikiamas tekstas. Žodžiai iš eilutės į kitą eilutę nekeliami. Žodžiai eilutėse
skiriami skyrikliais. Skyrikliai gali būti eilutės pradžioje bei gale, gali būti tuščios eilutės. Skyrikliai
žinomi. Pašalinkite visus žodžius, sudarytus iš nelyginio simbolių skaičiaus. Kartu šalinami ir visi
skyrikliai už jų*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace U4_5
{
    class Program
    {
        const string CFd = "Duomenys.txt";
        const string CFr = "Rezultatai.txt";
        const string CFa = "Analize.txt";


        static void Main(string[] args)
        {
            string symbols = " .,!?:;()\t";

            ProcessFile(CFd, CFr, CFa, symbols);

        }

        /// <summary>
        /// Reads the data file line by line, writes edited lines to the results file,
        /// and forms a formatted table of removed odd-length words in the analysis file.
        /// </summary>
        /// <param name="data">Input data file path.</param>
        /// <param name="result">Output results file path.</param>
        /// <param name="analysis">Output analysis file path.</param>
        /// <param name="symbols">String containing all word delimiter characters.</param>
        static void ProcessFile(string data, string result, string analysis, string symbols)
        {
            string[] lines = File.ReadAllLines(data, Encoding.GetEncoding(1257));
            string border = new string('-', 56);
            int lineNumber = 0;
            int totalRemoved = 0;

            using (var resultWriter = File.CreateText(result))
            using (var analysisWriter = File.CreateText(analysis))
            {
                analysisWriter.WriteLine(border);
                analysisWriter.WriteLine("| {0,-8} | {1,-20} | {2,8} | {3,7} |",
                    "Eilutė", "Pašalintas žodis", "Pradžia", "Ilgis");
                analysisWriter.WriteLine(border);

                foreach (string line in lines)
                {
                    lineNumber++;

                    if (line.Length > 0)
                    {
                        string editedLine = EditLine(line, symbols);
                        resultWriter.WriteLine(editedLine);

                        StringBuilder analysisRows = new StringBuilder();
                        totalRemoved += AnalyzeLine(line, lineNumber, symbols, analysisRows);
                        analysisWriter.Write(analysisRows.ToString());
                    }
                    else
                    {
                        resultWriter.WriteLine(line);
                    }
                }

                analysisWriter.WriteLine(border);
                analysisWriter.WriteLine("Iš viso pašalinta nelyginio ilgio žodžių: {0}", totalRemoved);
            }
        }

        /// <summary>
        /// Removes all odd-length words together with their trailing delimiters from a single line,
        /// while preserving leading delimiters and even-length words.
        /// </summary>
        /// <param name="line">Single text line from the input file.</param>
        /// <param name="symbols">String containing all word symbol characters.</param>
        /// <returns>Edited text line without odd-length words.</returns>
        static string EditLine(string line, string symbols)
        {
            StringBuilder result = new StringBuilder();
            string tempLine = line + symbols[0];
            int wordStart = 0;
            int wordLength = 0;
            bool keepSymbols = true;

            for (int i = 0; i < tempLine.Length; i++)
            {
                if (symbols.IndexOf(tempLine[i]) == -1)
                {
                    
                    if (wordLength == 0)
                    {
                        wordStart = i;
                    }
                    wordLength++;
                }
                else
                {
                    
                    if (wordLength > 0)
                    {
                        if (wordLength % 2 == 0)
                        {
                            result.Append(line.Substring(wordStart, wordLength));
                            keepSymbols = true;
                        }
                        else
                        {
                            keepSymbols = false;
                        }
                        wordLength = 0;
                    }

                    
                    if (i < line.Length && keepSymbols)
                    {
                        result.Append(line[i]);
                    }
                }
            }

            return result.ToString();
        }

        /// <summary>
        /// Finds all odd-length words in a single line and formats their details for the analysis file.
        /// </summary>
        /// <param name="line">Single text line from the input file.</param>
        /// <param name="lineNumber">1-based index of the current line.</param>
        /// <param name="symbols">String containing all word delimiter characters.</param>
        /// <param name="analysisRows">StringBuilder collecting formatted analysis rows.</param>
        /// <returns>Number of odd-length words found in the line.</returns>
        static int AnalyzeLine(string line, int lineNumber, string symbols, StringBuilder analysisRows)
        {
            string tempLine = line + symbols[0];
            int removedCount = 0;
            int wordStart = 0;
            int wordLength = 0;

            for (int i = 0; i < tempLine.Length; i++)
            {
                if (symbols.IndexOf(tempLine[i]) == -1)
                {
                    
                    if (wordLength == 0)
                    {
                        wordStart = i;
                    }
                    wordLength++;
                }
                else if (wordLength > 0)
                {
                   
                    if (wordLength % 2 != 0)
                    {
                        string oddWord = line.Substring(wordStart, wordLength);
                        analysisRows.AppendFormat("| {0,8:d} | {1,-20} | {2,8:d} | {3,7:d} |\n",
                            lineNumber, oddWord, wordStart, wordLength);
                        removedCount++;
                    }
                    wordLength = 0;
                }
            }

            return removedCount;
        }
    }
}