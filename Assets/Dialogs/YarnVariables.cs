using Yarn.Unity;

[System.CodeDom.Compiler.GeneratedCode("YarnSpinner", "3.3.2.0")]
public partial class YarnVariables : Yarn.Unity.InMemoryVariableStorage, Yarn.Unity.IGeneratedVariableStorage {
    // Accessor for Number $NMood
    public float NMood {
        get => this.GetValueOrDefault<float>("$NMood");
        set => this.SetValue<float>("$NMood", value);
    }

    // Accessor for Number $TMood
    public float TMood {
        get => this.GetValueOrDefault<float>("$TMood");
        set => this.SetValue<float>("$TMood", value);
    }

    // Accessor for Number $HMood
    public float HMood {
        get => this.GetValueOrDefault<float>("$HMood");
        set => this.SetValue<float>("$HMood", value);
    }

    // Accessor for Number $MoodLimit
    public float MoodLimit {
        get => this.GetValueOrDefault<float>("$MoodLimit");
        set => this.SetValue<float>("$MoodLimit", value);
    }

}
