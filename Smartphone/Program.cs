ISmartPhone hpHilda = new Iphone();

Fotografer fotografer = new Fotografer();
fotografer.Kerja(hpHilda);

hpHilda = new samsung();
fotografer.Kerja(hpHilda);

interface ISmartPhone
{
    public void AmbilFoto();

}

class Iphone : ISmartPhone
{
    public void AmbilFoto()
    {
        Console.WriteLine("Mengaktifkan sensor kamera premium...*Cekrek!*");
    }
}

class samsung : ISmartPhone
{
    public void AmbilFoto()
    {
        Console.WriteLine("Mengaktifkan fitur Beauty...*Cekrek!*");
    }
}

class Fotografer
{
    public void Kerja(ISmartPhone hp)
    {
        hp.AmbilFoto();
    }
}