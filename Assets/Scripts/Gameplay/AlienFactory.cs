using UnityEngine;

public static class AlienFactory
{
    private struct Spec
    {
        public int points;
        public Color color;
        public Vector3 scale;

        public Spec(int points, Color color, Vector3 scale)
        {
            this.points = points;
            this.color = color;
            this.scale = scale;
        }
    }

    private static readonly Spec[] Specs =
    {
        new Spec(30, Color.green, new Vector3(0.7f, 0.8f, 0.5f)),
        new Spec(20, Color.cyan, new Vector3(1.0f, 0.7f, 0.5f)),
        new Spec(20, Color.cyan, new Vector3(1.0f, 0.7f, 0.5f)),
        new Spec(10, Color.white, new Vector3(1.1f, 0.6f, 0.5f)),
        new Spec(10, Color.white, new Vector3(1.1f, 0.6f, 0.5f))
    };

    public static Alien Create(Alien prefab, Transform parent, int row)
    {
        Spec spec = Specs[Mathf.Clamp(row, 0, Specs.Length - 1)];
        Alien alien = Object.Instantiate(prefab, parent);
        alien.Configure(row, spec.points, spec.color, spec.scale);
        return alien;
    }
}
