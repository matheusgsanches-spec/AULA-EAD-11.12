public class Program
{
    public static void Main()
    {
        List<Materia> materias = new List<Materia>()
        {
            new Materia("Português", 8.5),
            new Materia("Matemática", 9.0),
            new Materia("Geografia", 7.8),
            new Materia("História", 9.0),
            new Materia("Física", 6.5)
        };

        double maiorNota = materias.Max(m => m.Nota);

        var melhoresMaterias = materias.Where(m => m.Nota == maiorNota).ToList();

        Console.WriteLine("Melhor(es) matéria(s):");
        foreach (var materia in melhoresMaterias)
        {
            Console.WriteLine($"{materia.Nome} - Nota: {materia.Nota}");
        }
    }
}
