using APBD_Cw2_s33872.users;
using APBD_Cw2_s33872.devices;
using APBD_Cw2_s33872.exceptions;
using APBD_Cw2_s33872.services;

//Dodawanie nowego sprzetu
var interfaceList = new List<string>();
interfaceList.Add("HDMI");
interfaceList.Add("USB");
interfaceList.Add("SATA");

var laptop = new Laptop("Dell",true,3999.99,"Blue",interfaceList,1000);
var camera = new Camera("Nikon",true,1999.99,"Black",100,10);
var camera2 = new Camera("Canon",true,5999.99,"Grey",200,20);
var projector = new Projector("Phillips",true,3999.99,"Red",200,10000);
var projector2 = new Projector("Maxwell",true,1999.99,"Blue",100,5000);

//Tworzenie nowych uzytkownikow
var student = new Student("Andrew","Garfield");
var emp = new Employee("Kwiryniusz","Apostocki");
var student2 = new Student("Jan","Kowalski");


//tworzenie grup wyporzyczen
var deviceList = new List<Device>();
deviceList.Add(laptop);
var deviceList2 = new List<Device>();
deviceList2.Add(camera);
var deviceList3 = new List<Device>();
deviceList3.Add(projector);

var lend = new Lend(student,deviceList, new DateTime(2020,12,2),new DateTime(2027,2,2),20.0);
var lend2 = new Lend(student,deviceList2, new DateTime(2020,12,2),new DateTime(2021,2,2),15.0);

//przekroczenie limitu wyprzyczen
Console.WriteLine("przekroczenie limitu\n");
try
{
    var lend3 = new Lend(student, deviceList3, new DateTime(2020, 12, 2), new DateTime(2021, 2, 2), 10.0);
}
catch (LendException le)
{
    Console.WriteLine(le);
}

Console.WriteLine("\n\n\n");
//proba wypozyczenia niedostepnego sprzetu
Console.WriteLine("Niedostepny sprzet\n");
try
{
    var lend4 = new Lend(emp, deviceList2, new DateTime(2020, 12, 2), new DateTime(2021, 2, 2), 15.0);
}
catch (UnavailableDeviceException ude)
{
    Console.WriteLine(ude);
}
Console.WriteLine("\n\n\n");

//Zwrot sprzetu w teminie
Console.WriteLine("Zwrot w terminie");
lend.ReturnOfThis();
Console.WriteLine($"Return date:{lend.ReturnDate} \tIs device Available after return: {lend.Devices[0].IsAvailable} \t Fine?: {lend.GetFine}");

//Zwrot sprzetu po terminie
Console.WriteLine("Zwrot po terminie");
lend2.ReturnOfThis();
Console.WriteLine($"Return date:{lend2.ReturnDate} \tIs device Available after return: {lend2.Devices[0].IsAvailable} \t Fine?: {lend2.GetFine}");


//Raport
//Dostepne urzadzenia
Console.WriteLine("Raport:");
Console.WriteLine("Dostepne urzadzenia:");
foreach (var device in Device.GetAvailableDevices)
{
    Console.WriteLine(device);
}


//Wyporzyczenia po terminie
Console.WriteLine("\n\nLista wyporzyczen po terminie:");
foreach (var len in Lend.GetOutdatedLends)
{
    Console.WriteLine(len);
}



//aktualne wyporzyczenia
Console.WriteLine("\n\nAktualne wyporzyczenia:\n");
var lend6 = new Lend(student, deviceList3, new DateTime(2020, 12, 2), new DateTime(2021, 2, 2), 10.0);
var lend7 = new Lend(emp, deviceList, new DateTime(2020, 12, 2), new DateTime(2021, 2, 2), 10.0);
foreach (var variable in GroupLend.Lends.Keys)
{
    Console.WriteLine($"User: {variable} has borrowed:");
    foreach (var len in GroupLend.Lends[variable])
    {
        Console.WriteLine(len);
    }
    Console.WriteLine();
}