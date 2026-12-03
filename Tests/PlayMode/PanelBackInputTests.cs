#if ENABLE_INPUT_SYSTEM
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace Dreamy.UI.Tests.PlayMode
{
    public sealed class BackInputTestPanel : UIPanel
    {
        public override bool CanBack => true;
        public override bool CanCache => true;
    }

    public sealed class PanelBackInputTests : InputTestFixture
    {
        [TestCase(Key.Escape, false)]
        [TestCase(Key.Space, true)]
        public void NewInput_OnlyEscapeClosesPanel(Key key, bool remainsVisible)
        {
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var root = new GameObject("Back input manager");
            try
            {
                var manager = root.AddComponent<PanelManager>();
                var panel = new GameObject("Back input panel").AddComponent<BackInputTestPanel>();
                panel.transform.SetParent(root.transform);
                panel.Init().GetAwaiter().GetResult();
                panel.PostInit().GetAwaiter().GetResult();
                panel.Show().GetAwaiter().GetResult();
                Press(keyboard[key]);
                Assert.That(keyboard[key].wasPressedThisFrame, Is.True);
                typeof(PanelManager).GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(manager, null);
                Assert.That(panel.gameObject.activeSelf, Is.EqualTo(remainsVisible));
            }
            finally { Object.DestroyImmediate(root); }
        }

        [Test]
        public void NewInput_NoKeyboard_DoesNotThrow()
        {
            var root = new GameObject("Back input manager");
            try
            {
                var manager = root.AddComponent<PanelManager>();
                Assert.That(Keyboard.current, Is.Null);
                Assert.DoesNotThrow(() => typeof(PanelManager)
                    .GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(manager, null));
            }
            finally { Object.DestroyImmediate(root); }
        }
    }
}
#endif
