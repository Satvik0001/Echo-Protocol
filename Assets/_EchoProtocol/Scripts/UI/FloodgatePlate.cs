using UnityEngine;
using UnityEngine.UI;

namespace EchoProtocol
{
    /// <summary>Two-ink station elevation, drawn in the coordinates of a 600 x 230 plate.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class FloodgatePlate : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect = GetPixelAdjustedRect();
            float scale = Mathf.Min(rect.width / 600f, rect.height / 230f);
            Vector2 origin = new Vector2(rect.xMin, rect.center.y - 115f * scale);
            var ink = StationPrint.Ink;
            var water = StationPrint.Enamel;
            var paper = StationPrint.Paper;
            var amber = new Color32(197, 109, 44, 255);

            void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color32 tint)
            {
                int start = mesh.currentVertCount;
                mesh.AddVert(origin + scale * a, tint, Vector2.zero);
                mesh.AddVert(origin + scale * b, tint, Vector2.zero);
                mesh.AddVert(origin + scale * c, tint, Vector2.zero);
                mesh.AddVert(origin + scale * d, tint, Vector2.zero);
                mesh.AddTriangle(start, start + 1, start + 2);
                mesh.AddTriangle(start, start + 2, start + 3);
            }

            void Block(float x, float y, float width, float height, Color32 tint)
            {
                Quad(new Vector2(x, y), new Vector2(x, y + height),
                    new Vector2(x + width, y + height), new Vector2(x + width, y), tint);
            }

            // Raised headwater at the intake, lower tailwater beyond the gated wall.
            Block(0, 24, 204, 68, water);
            Block(197, 24, 403, 27, water);
            for (int i = 0; i < 6; i++)
                Block(5 + (i % 3) * 6, 30 + i * 10, 170 - i * 12, 1.6f, paper);
            Block(0, 18, 600, 4, ink);
            Block(178, 96, 340, 8, ink);
            Block(188, 104, 328, 3, ink);
            for (int bay = 0; bay < 4; bay++)
            {
                int x = 195 + bay * 76;
                Block(x, 20, 13, 80, ink);
                if (bay == 3) break;
                Block(x + 13, 39, 63, 50, amber);
                for (int rib = 0; rib < 5; rib++) Block(x + 14, 44 + 9 * rib, 61, 2, ink);
                Block(x + 41, 89, 5, 39, ink);
                Block(x + 28, 125, 31, 8, ink);
            }
            // Glazed control cabin, pitched roof, aerial and service gantry.
            Block(420, 104, 78, 56, ink);
            for (int pane = 0; pane < 4; pane++) Block(428 + 16 * pane, 131, 12, 19, paper);
            Quad(new Vector2(413, 158), new Vector2(413, 165), new Vector2(504, 178), new Vector2(504, 158), ink);
            Block(483, 174, 2, 46, ink);
            Block(471, 207, 23, 2, ink);
            Block(475, 214, 17, 2, ink);
            Block(186, 142, 233, 3, ink);
            for (int post = 0; post < 9; post++) Block(188 + 28 * post, 108, 2, 35, ink);
            Block(524, 23, 4, 74, ink);
            for (int mark = 0; mark < 9; mark++) Block(528, 26 + mark * 8, mark % 2 == 0 ? 10 : 5, 2, ink);
            Block(0, 0, 600, 2, ink);
        }
    }
}
