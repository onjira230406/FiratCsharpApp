Console.WriteLine("Name: อรจิรา ฮาบละคร");
Console.WriteLine("Course, การเขียนโปรแกรมขั้นสูง");
Console.WriteLine("ฉันเป็นนักศึกษาที่กำลังศึกษาวิชา การเขียนโปรแกรมขั้นสูง ที่กำลังจะทำฉันเป็นบ้า");
strLine("-",30);
Console.WriteLine(".");
Console.Write("โปรแกรมแนะนำตัวเอง");
Console.WriteLine("โปรดกรอกชื่อของคุณ: ");
string name = Console.ReadLine();
Console.WriteLine("สวัสดี,  " + name + "!");
strLine("-",30);
Console.WriteLine("ขอบคุณที่ใช้โปรแกรมของฉัน");

//ทดสอบสร้างฟังชัน
void strLine(string strInput, int n)
{
    string strOutput = "";
    for (int i = 0; i < n; i++)
    {
        strOutput += strInput;

    }
    Console.WriteLine(strOutput);
}