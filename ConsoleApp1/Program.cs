//mohadese
//yek barname benevisid dastmozd yek kargar ra hesab konad ke saati 3.5 dolar migirad vali 5 darsad maliat kam mikonad
Console.Clear();
try
{
    await Task.Delay(1000);
    Console.ForegroundColor = ConsoleColor.Red;
    Console.Write("Saat: ");
    var saat = Convert.ToInt32(Console.ReadLine());
    var hoghogh = saat * 3.5;
    await Task.Delay(1000);
    var maliat = hoghogh * 5 / 100;
    await Task.Delay(1000);
    var daryafti = hoghogh - maliat;
    Console.WriteLine($"Hoghogh={hoghogh} ,Maliat={maliat} ,Daryafti={daryafti}");
    Console.ResetColor();
}
catch (FormatException)
{
    Console.WriteLine($"Adad vared nakardi!");
}
catch (OverflowException)
{
    Console.WriteLine("Ey baba! as man che entezari dari ");
}
catch
{
    Console.WriteLine("Ba modir tamas begir");
}
finally
{
    Console.WriteLine("Damet garm 💕");
}
Console.WriteLine("Khodahafez  🫥😂");



