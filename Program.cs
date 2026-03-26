using APBD_Cw2_s33872.users;
using APBD_Cw2_s33872.devices;
using APBD_Cw2_s33872.services;


var interfaceList = new List<string>();
interfaceList.Add("HDMI");
interfaceList.Add("USB");
interfaceList.Add("SATA");

var laptop = new Laptop("Dell",true,3999.99,"Blue",interfaceList,1000);
var camera = new Camera("Nikon",true,1999.99,"Black",100,10);
var projector = new Projector("Maxwell",true,1999.99,"Blue",100,10);

var student = new Student("Andrew","Garfield");
var emp = new Employee("Pymon","Szeszchala");

var deviceList = new List<Device>();
deviceList.Add(laptop);
var deviceList2 = new List<Device>();
deviceList2.Add(camera);
var deviceList3 = new List<Device>();
deviceList3.Add(projector);

var groupLend = new GroupLend();
var lend = new Lend(student,deviceList, new DateTime(2020,12,2),new DateTime(2021,2,2),10.0);
var lend2 = new Lend(student,deviceList2, new DateTime(2020,12,2),new DateTime(2021,2,2),10.0);
// var lend3 = new Lend(student,deviceList3, new DateTime(2020,12,2),new DateTime(2021,2,2),10.0);
foreach (var device in Device.Devices)
{
    Console.WriteLine(device);
}

Console.WriteLine("");

foreach (var device in Device.GetAvailableDevices)
{
    Console.WriteLine(device);
}

Console.WriteLine("");

foreach (var len in Lend.GetOutdatedLends)
{
    Console.WriteLine(len);
}