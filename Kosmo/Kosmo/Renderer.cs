using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using ClickableTransparentOverlay;
using ImGuiNET;

namespace Kosmo
{
    public class Renderer : Overlay
    {
        public Vector2 overlaySize = new Vector2(2560, 1440); // 2560, 1440 is default, set it to your screen size
        Vector2 windowLocation = new Vector2(0, 0); // if windowed fullscreen xy = 0
        public List<Entity> entitiesCopy = new List<Entity>();
        public Entity localPlayerCopy = new Entity();
        ImDrawListPtr drawListPtr;
        public bool esp = true;
        Vector4 teamColor = new Vector4(1, 1, 1, 1); //white color
        Vector4 enemyColor = new Vector4(1, 1, 1, 1);

        float boneThickness = 4;

        protected override void Render()
        {
            // draw menu
            ImGui.Begin("Kosmo");
            ImGui.Checkbox("esp", ref esp);
            ImGui.SliderFloat("bone thickness", ref boneThickness, 4, 500);
            // color scheme

            if (ImGui.CollapsingHeader("team color")) //team
                ImGui.ColorPicker4("##teamcolor", ref teamColor);

            if (ImGui.CollapsingHeader("enemy color")) //enemy
                ImGui.ColorPicker4("##enemycolor", ref enemyColor);

            if (esp)
            {
                DrawOverlay();
                DrawSkeletons();
            }
            ImGui.End();
        }

        void DrawSkeletons()
        {
            if (entitiesCopy.Count == 0 || entitiesCopy == null)
                return; //safety check

            List<Entity> tempEntities = new List<Entity>(entitiesCopy).ToList(); // make another copy


            drawListPtr = ImGui.GetWindowDrawList();
            uint uintColor;

            // loop through bones and draw
            foreach (Entity entity in tempEntities)
            {
                if (entity == null) continue;
                // get team or enemy color
                uintColor = localPlayerCopy.team == entity.team ? ImGui.ColorConvertFloat4ToU32(teamColor) : ImGui.ColorConvertFloat4ToU32(enemyColor);

                // check that entity is on screen
                if (entity.bones2d[2].X > 0 && entity.bones2d[2].Y > 0 && entity.bones2d[2].X < overlaySize.X && entity.bones2d[2].Y < overlaySize.Y)
                {
                    float currentBoneThickness = boneThickness / entity.distance;
                    // draw lines between bones
                    drawListPtr.AddLine(entity.bones2d[1], entity.bones2d[2], uintColor, currentBoneThickness);
                    drawListPtr.AddLine(entity.bones2d[1], entity.bones2d[3], uintColor, currentBoneThickness);
                    drawListPtr.AddLine(entity.bones2d[1], entity.bones2d[6], uintColor, currentBoneThickness);
                    drawListPtr.AddLine(entity.bones2d[3], entity.bones2d[4], uintColor, currentBoneThickness);
                    drawListPtr.AddLine(entity.bones2d[6], entity.bones2d[7], uintColor, currentBoneThickness);
                    drawListPtr.AddLine(entity.bones2d[4], entity.bones2d[5], uintColor, currentBoneThickness);
                    drawListPtr.AddLine(entity.bones2d[7], entity.bones2d[8], uintColor, currentBoneThickness);
                    drawListPtr.AddLine(entity.bones2d[1], entity.bones2d[0], uintColor, currentBoneThickness);
                    drawListPtr.AddLine(entity.bones2d[0], entity.bones2d[9], uintColor, currentBoneThickness);
                    drawListPtr.AddLine(entity.bones2d[0], entity.bones2d[11], uintColor, currentBoneThickness);
                    drawListPtr.AddLine(entity.bones2d[9], entity.bones2d[10], uintColor, currentBoneThickness);
                    drawListPtr.AddLine(entity.bones2d[11], entity.bones2d[12], uintColor, currentBoneThickness);
                    drawListPtr.AddCircleFilled(entity.bones2d[2], 3 + currentBoneThickness, uintColor);
                }
            }

        }


        void DrawOverlay() // the overlay
        {
            ImGui.SetNextWindowSize(overlaySize);
            ImGui.SetNextWindowPos(windowLocation);
            ImGui.Begin("overlay", ImGuiWindowFlags.NoDecoration
                | ImGuiWindowFlags.NoBackground
                | ImGuiWindowFlags.NoBringToFrontOnFocus
                | ImGuiWindowFlags.NoMove
                | ImGuiWindowFlags.NoInputs
                | ImGuiWindowFlags.NoCollapse
                | ImGuiWindowFlags.NoScrollbar
                | ImGuiWindowFlags.NoScrollWithMouse
                );
            ImGui.End();

        }
    }
}
