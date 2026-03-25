using Modul4_103022400053;

KodePaket kodePaket = new KodePaket();
Console.WriteLine("Kode paket Basic: " + kodePaket.getKodePaket("Basic"));
Console.WriteLine("Kode paket Student: " + kodePaket.getKodePaket("Student"));

Console.WriteLine();

MesinKopi mesinKopi = new MesinKopi();
mesinKopi.changeState(MesinKopi.Action.POWER_ON);
mesinKopi.changeState(MesinKopi.Action.START_BREW);
mesinKopi.changeState(MesinKopi.Action.FINISH_BREW);
mesinKopi.changeState(MesinKopi.Action.START_MAINTENANCE);
mesinKopi.changeState(MesinKopi.Action.FINISH_MAINTENANCE);
mesinKopi.changeState(MesinKopi.Action.POWER_OFF);
mesinKopi.changeState(MesinKopi.Action.START_BREW);