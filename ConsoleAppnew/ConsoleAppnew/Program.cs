// 1.Verilmiş Arrayın elementlərinin cəmini ekrana çap edin
int[] elementler = { 23, 34, 56, 71, 12 };
int cem = 0;
for (int i = 0; i < elementler.Length; i++)
{
    cem += elementler[i];
}
Console.WriteLine(cem);