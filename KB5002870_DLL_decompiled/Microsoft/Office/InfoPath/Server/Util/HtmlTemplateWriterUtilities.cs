using System.Collections;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Controls;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class HtmlTemplateWriterUtilities
{
	internal class EventHandler
	{
		internal const string OnClickHandler = "OnClick";

		internal const string OnMouseOverHandler = "OnMouseOver";

		internal const string OnMouseOutHandler = "OnMouseOut";

		internal const string OnMouseDownHandler = "OnMouseDown";

		internal const string OnMouseUpHandler = "OnMouseUp";

		internal const string OnChangeHandler = "OnChange";

		internal const string OnFocusHandler = "OnFocus";

		internal const string OnBlurHandler = "OnBlur";

		internal const string OnLoadHandler = "OnLoad";

		internal const string OnKeyDownHandler = "OnKeyDown";

		internal const string OnKeyPressHandler = "OnKeyPress";

		internal const string OnKeyUpHandler = "OnKeyUp";

		internal const string OnResizeHandler = "OnResize";

		internal const string OnPropertyChangeHandler = "OnPropertyChange";

		internal const string OnInputHandler = "OnInput";

		internal const string OnDblClickHandler = "OnDblClick";

		internal const string OnFocusInHandler = "OnFocusIn";

		internal const string OnScrollHandler = "OnScroll";
	}

	internal static void WriteEventHandlers(HtmlTemplateWriter writer, ControlManifest controlManifest)
	{
		IEnumerable scriptEvents = controlManifest.GetScriptEvents();
		if (scriptEvents == null)
		{
			return;
		}
		foreach (ControlManifest.ScriptEvents item in scriptEvents)
		{
			HtmlAttribute eventAttribute = HtmlAttribute.CanAddSignature;
			string strEventHandler = string.Empty;
			bool flag = true;
			switch (item)
			{
			case ControlManifest.ScriptEvents.OnBlur:
				eventAttribute = HtmlAttribute.OnBlur;
				strEventHandler = "OnBlur";
				break;
			case ControlManifest.ScriptEvents.OnChange:
				eventAttribute = HtmlAttribute.OnChange;
				strEventHandler = "OnChange";
				break;
			case ControlManifest.ScriptEvents.OnClick:
				eventAttribute = HtmlAttribute.OnClick;
				strEventHandler = "OnClick";
				break;
			case ControlManifest.ScriptEvents.OnMouseOut:
				eventAttribute = HtmlAttribute.OnMouseOut;
				strEventHandler = "OnMouseOut";
				break;
			case ControlManifest.ScriptEvents.OnMouseOver:
				eventAttribute = HtmlAttribute.OnMouseOver;
				strEventHandler = "OnMouseOver";
				break;
			case ControlManifest.ScriptEvents.OnMouseDown:
				eventAttribute = HtmlAttribute.OnMouseDown;
				strEventHandler = "OnMouseDown";
				break;
			case ControlManifest.ScriptEvents.OnMouseUp:
				eventAttribute = HtmlAttribute.OnMouseUp;
				strEventHandler = "OnMouseUp";
				break;
			case ControlManifest.ScriptEvents.OnFocus:
				eventAttribute = HtmlAttribute.OnFocus;
				strEventHandler = "OnFocus";
				break;
			case ControlManifest.ScriptEvents.OnKeyDown:
				eventAttribute = HtmlAttribute.OnKeyDown;
				strEventHandler = "OnKeyDown";
				break;
			case ControlManifest.ScriptEvents.OnKeyPress:
				eventAttribute = HtmlAttribute.OnKeyPress;
				strEventHandler = "OnKeyPress";
				break;
			case ControlManifest.ScriptEvents.OnKeyUp:
				eventAttribute = HtmlAttribute.OnKeyUp;
				strEventHandler = "OnKeyUp";
				break;
			case ControlManifest.ScriptEvents.OnResize:
				eventAttribute = HtmlAttribute.OnResize;
				strEventHandler = "OnResize";
				break;
			case ControlManifest.ScriptEvents.OnPropertyChange:
				eventAttribute = HtmlAttribute.OnPropertyChange;
				strEventHandler = "OnPropertyChange";
				break;
			case ControlManifest.ScriptEvents.OnInput:
				eventAttribute = HtmlAttribute.OnInput;
				strEventHandler = "OnInput";
				break;
			case ControlManifest.ScriptEvents.OnDblClick:
				eventAttribute = HtmlAttribute.OnDblClick;
				strEventHandler = "OnDblClick";
				break;
			case ControlManifest.ScriptEvents.OnFocusIn:
				eventAttribute = HtmlAttribute.OnFocusIn;
				strEventHandler = "OnFocusIn";
				break;
			case ControlManifest.ScriptEvents.OnScroll:
				eventAttribute = HtmlAttribute.OnScroll;
				strEventHandler = "OnScroll";
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				WriteEventHandler(writer, controlManifest.ScriptClass, eventAttribute, strEventHandler);
			}
		}
	}

	internal static void WriteEventHandler(HtmlTemplateWriter writer, string strScriptClass, HtmlAttribute eventAttribute, string strEventHandler)
	{
		string value = string.Format(CultureInfo.InvariantCulture, "return ({0}.{1}(this, event));", new object[2] { strScriptClass, strEventHandler });
		writer.WriteAttribute(eventAttribute, value);
	}

	internal static void WriteSpecialAttribute(HtmlTemplateWriter writer, HtmlAttribute attribute, int specialValue)
	{
		WriteSpecialAttribute(writer, attribute, specialValue, HtmlEncodingType.AttributeValueEncoding);
	}

	internal static void WriteSpecialAttribute(HtmlTemplateWriter writer, HtmlAttribute attribute, int specialValue, HtmlEncodingType encodingType)
	{
		writer.WriteStartAttribute(attribute, verifiedSafeValue: false);
		writer.WriteSpecialAttributeValue(specialValue, encodingType);
		writer.WriteEndAttribute();
	}

	internal static void WriteConditionalAttribute(HtmlTemplateWriter writer, HtmlAttribute attribute, int specialValue)
	{
		writer.WriteStartCondition(specialValue);
		WriteSpecialAttribute(writer, attribute, specialValue);
		writer.WriteEndCondition();
	}

	internal static void WriteConditionalAttribute(HtmlTemplateWriter writer, HtmlAttribute attribute, int specialValue, string value)
	{
		writer.WriteStartCondition(specialValue);
		writer.WriteAttribute(attribute, value);
		writer.WriteEndCondition();
	}

	internal static void WriteSpecialAttributeIdWithExtender(HtmlTemplateWriter writer, string extender)
	{
		writer.WriteStartAttribute(HtmlAttribute.Id);
		writer.WriteSpecialAttributeValue(102);
		writer.WriteAttributeValue("_" + extender);
		writer.WriteEndAttribute();
	}
}
