using BaseLib.Abstracts;
using Celestial.CelestialCode.Extensions;
using Godot;

namespace Celestial.CelestialCode.Character;

public class CelestialPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Celestial.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}