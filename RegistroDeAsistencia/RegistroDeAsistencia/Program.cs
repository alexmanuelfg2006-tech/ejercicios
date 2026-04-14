using RegistroDeAsistencia;

Console.WriteLine("Registro De Asistencia");

Empleado Trabajador1 = new("Carlos", "Perez", 0);
Empleado Trabajador2 = new("Ana", "Gomez", 0);

Trabajador1.RegistrarDiaTrabajado();
Trabajador1.RegistrarDiaTrabajado();
Trabajador1.RegistrarDiaTrabajado();
Trabajador1.RegistrarDiaTrabajado();
Trabajador1.RegistrarDiaTrabajado();

Trabajador2.RegistrarDiaTrabajado();
Trabajador2.RegistrarDiaTrabajado();
Trabajador2.RegistrarDiaTrabajado();

Console.WriteLine($"{Trabajador1.MostrarResumen()}");
Console.WriteLine($"{Trabajador2.MostrarResumen()}");

