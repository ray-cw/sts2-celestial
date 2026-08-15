using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Celestial.CelestialCode.Character;
using Celestial.CelestialCode.Extensions;

namespace Celestial.CelestialCode.Potions;

[Pool(typeof(CelestialPotionPool))]
public abstract class CelestialPotion : CustomPotionModel
{
	public override string? CustomPackedImagePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();
	public override string? CustomPackedOutlinePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}