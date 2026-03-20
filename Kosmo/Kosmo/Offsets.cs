using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kosmo
{
    public static class Offsets //https://github.com/a2x/cs2-dumper
    {
        // offsets.cs
        public static int dwLocalPlayerPawn = 0x2069B50;
        public static int dwEntityList = 0x24AF268;
        public static int dwViewMatrix = 0x230FF20;

        // client_dll.cs
        public static int m_hPlayerPawn = 0x90C;
        public static int m_vOldOrigin = 0x1588;
        public static int m_iTeamNum = 0x3F3;
        public static int m_lifeState = 0x35C;
        public static int m_modelState = 0x160;
        public static int m_pGameSceneNode = 0x338;
    }
}
