using System.Collections.Generic;
using System.Xml;
using UnityEngine;

namespace Orbit.Macros {
    using Parser;
    using Schema.Attributes;
    using TypeSetters;

    [RequiresProperty("ID")]
    [RequiresProperty("ValueA")]
    [RequiresProperty("ValueB")]
    public class BoolOrMacro : Macro<BoolOrMacro.BoolOrMacroData> {
        public struct BoolOrMacroData {
            public string ID;
            public bool A;
            public bool B;
            public UIValue AValue;
            public UIValue BValue;
        }
        public override string Tag => "BOOL_OR";

        public override Dictionary<string, TypeSetter<BoolOrMacroData>> Setters => new() {
            {"ID", new StringSetter<BoolOrMacroData>((ref BoolOrMacroData data, string value) => data.ID = value) },
            {"A", new BoolSetter<BoolOrMacroData>((ref BoolOrMacroData data, bool value) => data.A = value) },
            {"B", new BoolSetter<BoolOrMacroData>((ref BoolOrMacroData data, bool value) => data.B = value) },
        };

        public override Dictionary<string, TypeSetter<BoolOrMacroData, UIValue>> ValueSetters => new() {
            {"A", new ObjectSetter<BoolOrMacroData, UIValue>((ref BoolOrMacroData data, UIValue value) => data.AValue = value) },
            {"B", new ObjectSetter<BoolOrMacroData, UIValue>((ref BoolOrMacroData data, UIValue value) => data.BValue = value) }
        };

        public override void Execute(XmlNode node, GameObject parent, OrbitRenderData renderData, BoolOrMacroData data) {
            UIValue value = renderData.SetValue(data.ID, data.A || data.B);
            void UpdateValue() {
                value.SetValue(data.AValue.GetValue<bool>() || data.BValue.GetValue<bool>());
            }
            data.AValue.OnChange += UpdateValue;
            data.BValue.OnChange += UpdateValue;
        }
    }
}