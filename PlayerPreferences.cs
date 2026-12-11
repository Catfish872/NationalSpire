using Godot;
using MegaCrit.Sts2.Core.Modding;

namespace NationalSpire;

internal static class PlayerPreferences
{
    private static string Name(string legacy) => "preferences/" + Path.GetFileName(legacy);

    internal static Error Load(ConfigFile config, string legacy)
    {
        var storage = ModStorage.For("NationalSpire");
        string name = Name(legacy);
        if (storage.Exists(name))
            return storage.ReadText(name) is {} text ? config.Parse(text) : Error.FileCantRead;
        var result = config.Load(legacy);
        if (result == Error.Ok) Save(config, legacy);
        return result;
    }

    internal static Error Save(ConfigFile config, string legacy) =>
        ModStorage.For("NationalSpire").WriteText(Name(legacy), config.EncodeToText()) ? Error.Ok : Error.FileCantWrite;
}
