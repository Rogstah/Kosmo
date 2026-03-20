using Kosmo;
using Swed64;
using System.Collections.Generic;
using System.Numerics;

// init swed

Swed swed = new Swed("cs2");

IntPtr client = swed.GetModuleBase("client.dll");

// additional memory reader
Reader reader = new Reader(swed);

// imgui stuff

Renderer renderer = new Renderer();
renderer.Start().Wait();

// entity handling

List<Entity> entities = new List<Entity>(); // all entities
Entity localPlayer = new Entity(); // our character
Vector2 screen = new Vector2(2560, 1440); // our game screen, you need to use windowed fullscreen mode or it wont work

renderer.overlaySize = screen; // write over default

// bone esp loop

while  (true) // always run
{
    // remove old entities and clear console
    entities.Clear();
    Console.Clear();

    // get entity list
    IntPtr entityList = swed.ReadPointer(client, Offsets.dwEntityList);

    // first entry
    IntPtr listEntry = swed.ReadPointer(entityList, 0x10);

    // update localplayer
    localPlayer.pawnAddress = swed.ReadPointer(client, Offsets.dwLocalPlayerPawn);
    localPlayer.team = swed.ReadInt(localPlayer.pawnAddress, Offsets.m_iTeamNum);
    localPlayer.origin = swed.ReadVec(localPlayer.pawnAddress, Offsets.m_vOldOrigin);

    // loop through entity list

    for (int i = 0; i  < 64;  i++) // 64 controllers
    {
        if (listEntry == IntPtr.Zero)
            continue;

        // get current controller
        IntPtr currentController = swed.ReadPointer(listEntry, i * 0x78);

        if (currentController == IntPtr.Zero)
            continue;

        // get current pawn
        int pawnHandle = swed.ReadInt(currentController, Offsets.m_hPlayerPawn);

        if (pawnHandle == 0)
            continue;

        // second entry
        IntPtr listEntry2 = swed.ReadPointer(entityList, 0x8 * ((pawnHandle & 0x7FFF) >> 9) + 0x10);

        // get pawn
        IntPtr currentPawn = swed.ReadPointer(listEntry2, 0x78 * (pawnHandle & 0x1FF));

        if (currentPawn == localPlayer.pawnAddress) // if they are us
            continue;

        IntPtr sceneNode = swed.ReadPointer(currentPawn, Offsets.m_pGameSceneNode);
        IntPtr boneMatrix = swed.ReadPointer(sceneNode, Offsets.m_modelState + 0x80);

        // get viewmatrix
        ViewMatrix viewMatrix = reader.readMatrix(client + Offsets.dwViewMatrix);

        // get pawn attributes

        int team = swed.ReadInt(currentPawn, Offsets.m_iTeamNum);
        uint lifeState = swed.ReadUInt(currentPawn, Offsets.m_lifeState);

        // check if alive
        if (lifeState != 256)
            continue;

        Entity entity = new Entity();

        entity.pawnAddress = currentPawn;
        entity.controllerAddress = currentController;
        entity.team = team;
        entity.lifeState = lifeState;
        entity.origin = swed.ReadVec(currentPawn, Offsets.m_vOldOrigin);
        entity.distance = Vector3.Distance(entity.origin, localPlayer.origin);
        entity.bones = reader.ReadBones(boneMatrix);
        entity.bones2d = reader.ReadBones2d(entity.bones, viewMatrix, screen);

        entities.Add(entity);

        // draw to console
        Console.ForegroundColor = ConsoleColor.Green;

        if (team != localPlayer.team)
        {
            Console.ForegroundColor = ConsoleColor.Red; // if opposite team
        }

        Console.ResetColor();
    }
    // fetch over to renderer
    renderer.entitiesCopy = entities;
    renderer.localPlayerCopy = localPlayer;
    Thread.Sleep(3);
}