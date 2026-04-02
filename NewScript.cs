using Godot;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Logging;

namespace sts2tracker;

[ModInitializer("ModLoaded")]
public static class sts2tracker {
	public static void ModLoaded() {
		Log.Warn("MOD FINISHED LOADING");
	}
}
