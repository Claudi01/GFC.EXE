"""Abra no Blender 5 e execute como script para montar o blockout da Área de Carga."""

import sys
from pathlib import Path

import bpy
from mathutils import Vector


COLLECTIONS = {
    "Estrutura": "01 Estrutura da área de carga",
    "Containers": "02 Contêineres",
    "Salas": "03 Divisórias",
    "SalaEletrica": "04 Sala elétrica e escadas",
    "Equipamentos": "05 Equipamentos elétricos",
    "Acabamento": "06 Acabamento da elétrica",
    "Compartimentos": "07 Esconderijos",
}


def camera(scene, collection, name, position, target, lens):
    data = bpy.data.cameras.new(name)
    data.lens = lens
    data.clip_end = 300
    obj = bpy.data.objects.new(name, data)
    collection.objects.link(obj)
    obj.location = position
    obj.rotation_euler = (Vector(target) - obj.location).to_track_quat("-Z", "Y").to_euler()
    scene.camera = obj
    return obj


def build(source_folder):
    obj_path = source_folder / "AreaDeCarga_Blockout.obj"
    if not obj_path.is_file():
        raise FileNotFoundError(obj_path)

    if bpy.data.scenes.get("GFC.EXE - Área de Carga"):
        raise RuntimeError("Abra um arquivo novo para montar outra cópia da Área de Carga.")

    scene = bpy.data.scenes.new("GFC.EXE - Área de Carga")
    bpy.context.window.scene = scene
    scene.unit_settings.system = "METRIC"
    bpy.ops.wm.obj_import(
        filepath=str(obj_path),
        forward_axis="NEGATIVE_Y",
        up_axis="Z",
    )

    groups = {}
    for prefix, label in COLLECTIONS.items():
        groups[prefix] = bpy.data.collections.new(label)
        scene.collection.children.link(groups[prefix])

    for obj in tuple(scene.objects):
        prefix, _, name = obj.name.partition("__")
        group = groups.get(prefix)
        if group is None:
            continue
        group.objects.link(obj)
        for old_group in tuple(obj.users_collection):
            if old_group != group:
                old_group.objects.unlink(obj)
        obj.name = name
        if prefix == "Estrutura" and name.startswith("Teto_"):
            obj.hide_set(True)

    viewpoints = bpy.data.collections.new("08 Câmeras de referência")
    scene.collection.children.link(viewpoints)
    camera(scene, viewpoints, "Entrada da elétrica", (5.91, 17.08, 2.34), (9.8, 24.0, 2.68), 24)
    camera(scene, viewpoints, "Passarela e console", (18.5, 21.0, 8.54), (21.2, 23.9, 8.30), 28)
    overview = camera(scene, viewpoints, "Área de Carga - geral", (70, -59, 68), (0, 5, 0), 31)

    for area in bpy.context.screen.areas:
        if area.type != "VIEW_3D":
            continue
        view = area.spaces.active
        view.shading.color_type = "MATERIAL"
        view.region_3d.view_rotation = overview.rotation_euler.to_quaternion()
        view.region_3d.view_location = (0, 0, 4)
        view.region_3d.view_distance = 86

    if not all(len(group.objects) > 0 for group in groups.values()):
        raise RuntimeError("Uma ou mais coleções ficaram vazias após importar o OBJ.")
    print(f"Blockout criado com {sum(len(group.objects) for group in groups.values())} objetos.")

    outfile = source_folder / "AreaDeCarga_Blockout.blend"
    if not outfile.exists():
        bpy.ops.wm.save_as_mainfile(filepath=str(outfile))
    else:
        print(f"O arquivo já existe e continua no disco: {outfile}")


if __name__ == "__main__":
    inputs = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    folder = Path(inputs[0]).resolve() if inputs else Path(__file__).resolve().parent
    build(folder)
