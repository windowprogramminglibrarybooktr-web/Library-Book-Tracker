
using System;
using System.IO;
using System.Text;

namespace AttendanceLogger
{
    class Program
    {
        static void Main(string[] args)
        {
            string path = "attendance.txt";

            try
            {
                // 1. FileStream: WRITE and READ the header
                using (FileStream fs = new FileStream(
                    path,
                    FileMode.OpenOrCreate,
                    FileAccess.ReadWrite))
                {
                    // Write header only if the file is empty
                    if (fs.Length == 0)
                    {
                        byte[] data = Encoding.UTF8.GetBytes(
                            "Daily Student Attendance Log" +
                            Environment.NewLine);

                        fs.Write(data, 0, data.Length);
                    }

                    // READ the header back
                    fs.Position = 0;

                    byte[] buffer = new byte[Encoding.UTF8.GetByteCount(
                        "Daily Student Attendance Log" +
                        Environment.NewLine)];

                    int bytesRead = fs.Read(
                        buffer, 0, buffer.Length);

                    Console.WriteLine("Header read from file:");
                    Console.WriteLine(
                        Encoding.UTF8.GetString(buffer, 0, bytesRead));
                }

                // 2. StreamWriter: Save 3 student names with timestamps
                using (StreamWriter writer = new StreamWriter(
                    path, true, Encoding.UTF8))
                {
                    for (int i = 1; i <= 3; i++)
                    {
                        Console.Write("Enter student name: ");
                        string name = Console.ReadLine();

                        // Validate student name
                        if (string.IsNullOrWhiteSpace(name))
                        {
                            Console.WriteLine(
                                "Student name cannot be empty.");

                            i--;
                            continue;
                        }

                        // Consistent date and time format
                        string timestamp = DateTime.Now.ToString(
                            "yyyy-MM-dd HH:mm:ss");

                        writer.WriteLine(
                            name.Trim() + " - " + timestamp);
                    }
                }

                Console.WriteLine("\nData Saved Successfully!");

                // 3. TextReader: Read the file independently

                // Read one line
                using (TextReader tr = File.OpenText(path))
                {
                    Console.WriteLine("\nThe First Line:");
                    Console.WriteLine(tr.ReadLine());
                }

                // Read the first 10 characters
                using (TextReader tr = File.OpenText(path))
                {
                    char[] ch = new char[10];

                    int count = tr.ReadBlock(
                        ch, 0, ch.Length);

                    Console.WriteLine("\nThe First 10 Characters:");
                    Console.WriteLine(new string(ch, 0, count));
                }

                // Read the entire file
                using (TextReader tr = File.OpenText(path))
                {
                    Console.WriteLine("\nThe Entire File:");
                    Console.WriteLine(tr.ReadToEnd());
                }
            }

            // 4. Specific exception handling
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine(
                    "Access denied: " + ex.Message);
            }
            catch (DirectoryNotFoundException ex)
            {
                Console.WriteLine(
                    "Folder not found: " + ex.Message);
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine(
                    "File not found: " + ex.Message);
            }
            catch (IOException ex)
            {
                Console.WriteLine(
                    "File operation failed: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Unexpected error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine(
                    "\nFinally block always executes.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
