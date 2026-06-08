using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using AngleSharp.Dom;
using AngleSharp.Dom.Html;
using AngleSharp.Parser.Html;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.Internal.SitePages;

public static class ContentSerializer
{
	private static class LegacyContentSerializer
	{
		private const string ControlDataAttributeName = "data-sp-controldata";

		private static Guid skipJsonUrlDecodingKillSwitch = new Guid("{3784B35B-6CE0-420D-8A54-48181FE69862}");

		private static void RenderInnerHtml(JObject o, HtmlTextWriter htmlWriter)
		{
			string text = (string)o["webPartId"];
			if (text != null)
			{
				htmlWriter.AddAttribute("data-sp-componentId", string.Empty);
				htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
				htmlWriter.Write(text);
				htmlWriter.RenderEndTag();
			}
			string value = (string)o["innerHTML"];
			if (!string.IsNullOrEmpty(value))
			{
				htmlWriter.Write(value);
				return;
			}
			JToken obj = o["webPartData"];
			JObject val = (JObject)(object)((obj is JObject) ? obj : null);
			if (val != null)
			{
				string value2 = (string)val["htmlProperties"];
				if (!string.IsNullOrEmpty(value2))
				{
					htmlWriter.AddAttribute("data-sp-htmlproperties", string.Empty);
					htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
					htmlWriter.Write(value2);
					htmlWriter.RenderEndTag();
				}
			}
		}

		private static void ProcessStartObject(JsonTextReader jsonReader, HtmlTextWriter htmlWriter)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected O, but got Unknown
			StringBuilder stringBuilder = new StringBuilder(1009);
			JsonTextWriter val = new JsonTextWriter((TextWriter)new StringWriter(stringBuilder));
			try
			{
				JObject val2 = JObject.Load((JsonReader)(object)jsonReader);
				((JToken)val2).WriteTo((JsonWriter)(object)val, (JsonConverter[])(object)new JsonConverter[0]);
				htmlWriter.AddAttribute("data-sp-controldata", Uri.EscapeUriString(stringBuilder.ToString()));
				htmlWriter.AddAttribute("data-sp-canvascontrol", string.Empty);
				htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
				RenderInnerHtml(val2, htmlWriter);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			htmlWriter.RenderEndTag();
		}

		public static string ToHtml(string json)
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Invalid comparison between Unknown and I4
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageContentSerializer.ToHtml", TaggingUtilities.ReserveTag(20517711u), TaggingUtilities.ReserveTag(20517712u), TaggingUtilities.ReserveTag(20517713u));
			using (new SPMonitoredScope("ContentSerializer.ToHtml", TraceSeverity.Medium, new SPExecutionTimeCounter()))
			{
				try
				{
					string text = json;
					if (!SPKillSwitch.IsActivated(skipJsonUrlDecodingKillSwitch, "11/11/2016", "Skip json url decoding."))
					{
						text = HttpUtility.UrlDecode(json);
					}
					JsonTextReader val = new JsonTextReader((TextReader)new StringReader(text));
					try
					{
						StringBuilder stringBuilder = new StringBuilder((int)Math.Ceiling(1.45 * (double)text.Length));
						HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder), null);
						htmlTextWriter.NewLine = string.Empty;
						using (HtmlTextWriter htmlTextWriter2 = htmlTextWriter)
						{
							htmlTextWriter2.RenderBeginTag(HtmlTextWriterTag.Div);
							while (((JsonReader)val).Read())
							{
								JsonToken tokenType = ((JsonReader)val).TokenType;
								if ((int)tokenType == 1)
								{
									ProcessStartObject(val, htmlTextWriter2);
								}
							}
							htmlTextWriter2.RenderEndTag();
						}
						sPReliabilityMonitor.Success();
						return stringBuilder.ToString();
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (Exception ex)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20517714u), ex);
					throw;
				}
			}
		}

		public static string ToJson(string html)
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Expected O, but got Unknown
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Expected O, but got Unknown
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageContentSerializer.ToJson", TaggingUtilities.ReserveTag(20517715u), TaggingUtilities.ReserveTag(20517716u), TaggingUtilities.ReserveTag(20517717u));
			using (new SPMonitoredScope("ContentSerializer.ToJson", TraceSeverity.Medium, new SPExecutionTimeCounter()))
			{
				try
				{
					HtmlParser val = new HtmlParser();
					IHtmlDocument val2 = val.Parse(html);
					int capacity = (int)Math.Ceiling(0.65 * (double)html.Length);
					StringBuilder stringBuilder = new StringBuilder(capacity);
					JsonTextWriter val3 = new JsonTextWriter((TextWriter)new StringWriter(stringBuilder));
					try
					{
						((JsonWriter)val3).WriteStartArray();
						IElement firstElementChild = ((IParentNode)((IDocument)val2).Body).FirstElementChild;
						if (firstElementChild != null)
						{
							foreach (IHtmlDivElement item in ((IEnumerable)((IParentNode)firstElementChild).Children).OfType<IHtmlDivElement>())
							{
								string text = HttpUtility.UrlDecode(((IElement)item).GetAttribute("data-sp-controldata"));
								JObject val4 = JObject.Parse(text);
								string innerHtml = ((IElement)item).InnerHtml;
								if (!string.IsNullOrWhiteSpace(innerHtml))
								{
									val4["innerHTML"] = JToken.op_Implicit(innerHtml);
								}
								((JToken)val4).WriteTo((JsonWriter)(object)val3, (JsonConverter[])(object)new JsonConverter[0]);
							}
						}
						((JsonWriter)val3).WriteEndArray();
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
					sPReliabilityMonitor.Success();
					return stringBuilder.ToString();
				}
				catch (Exception ex)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20517718u), ex);
					throw;
				}
			}
		}
	}

	private static class ContentSerializerV1
	{
		private enum CanvasControlType
		{
			WebPart = 3,
			RichTextEditor
		}

		private const string ControlTypePropertyName = "controlType";

		private const string InnerHTMLPropertyName = "innerHTML";

		private const string WebPartIdPropertyName = "webPartId";

		private const string WebPartDataPropertyName = "webPartData";

		private const string DataVersionPropertyName = "dataVersion";

		private const string WebPartHtmlPropertiesPropertyName = "htmlProperties";

		private const string ServerProcessedContentPropertyName = "serverProcessedContent";

		private const string HtmlStringsPropertyName = "htmlStrings";

		private const string SearchablePlainTextsPropertyName = "searchablePlainTexts";

		private const string ImageSourcesPropertyName = "imageSources";

		private const string CustomMetadataPropertyName = "customMetadata";

		private const string LinksPropertyName = "links";

		private const string ComponentDependenciesPropertyName = "componentDependencies";

		private const string ComponentDependencyAttributeName = "data-sp-component-dependency";

		private const string CanvasControlAttributeName = "data-sp-canvascontrol";

		private const string CanvasDataVersionAttributeName = "data-sp-canvasdataversion";

		private const string ControlDataAttributeName = "data-sp-controldata";

		private const string RichTextEditorAttributeName = "data-sp-rte";

		private const string ServerProcessedContentPropNameAttributeName = "data-sp-prop-name";

		private const string SearchablePlainTextAttributeName = "data-sp-searchableplaintext";

		private const string CustomDataNamePrefix = "data-sp-cust-";

		private static CanvasControlType? GetCanvasControlType(JToken o)
		{
			return (CanvasControlType?)o.Value<int?>((object)"controlType");
		}

		private static void RenderServerProcessedContent(JObject serverProcessedContent, HtmlTextWriter htmlWriter)
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Expected O, but got Unknown
			JToken obj = serverProcessedContent["htmlStrings"];
			JObject val = (JObject)(object)((obj is JObject) ? obj : null);
			if (val != null)
			{
				foreach (JProperty item in val.Properties())
				{
					htmlWriter.AddAttribute("data-sp-prop-name", item.Name);
					htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
					htmlWriter.Write(((object)item.Value).ToString());
					htmlWriter.RenderEndTag();
				}
			}
			bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexImageCustomMetadata);
			IDictionary<string, IDictionary<string, object>> dictionary = null;
			if (flag)
			{
				JToken obj2 = serverProcessedContent["customMetadata"];
				JObject val2 = (JObject)(object)((obj2 is JObject) ? obj2 : null);
				if (val2 != null)
				{
					dictionary = new Dictionary<string, IDictionary<string, object>>();
					foreach (JProperty item2 in val2.Properties())
					{
						Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
						foreach (JProperty item3 in (IEnumerable<JToken>)item2.Value)
						{
							JProperty val3 = item3;
							dictionary2.Add(val3.Name, val3.Value);
						}
						dictionary.Add(item2.Name, dictionary2);
					}
				}
			}
			JToken obj3 = serverProcessedContent["searchablePlainTexts"];
			JObject val4 = (JObject)(object)((obj3 is JObject) ? obj3 : null);
			if (val4 != null)
			{
				foreach (JProperty item4 in val4.Properties())
				{
					htmlWriter.AddAttribute("data-sp-prop-name", item4.Name);
					htmlWriter.AddAttribute("data-sp-searchableplaintext", "true");
					htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
					htmlWriter.Write(((object)item4.Value).ToString());
					htmlWriter.RenderEndTag();
				}
			}
			JToken obj4 = serverProcessedContent["imageSources"];
			JObject val5 = (JObject)(object)((obj4 is JObject) ? obj4 : null);
			if (val5 != null)
			{
				foreach (JProperty item5 in val5.Properties())
				{
					htmlWriter.AddAttribute("data-sp-prop-name", item5.Name);
					htmlWriter.AddAttribute("src", ((object)item5.Value).ToString());
					if (flag && dictionary != null && dictionary.ContainsKey(item5.Name))
					{
						IDictionary<string, object> dictionary3 = dictionary[item5.Name];
						foreach (KeyValuePair<string, object> item6 in dictionary3)
						{
							string name = "data-sp-cust-" + item6.Key;
							htmlWriter.AddAttribute(name, item6.Value.ToString());
						}
					}
					htmlWriter.RenderBeginTag(HtmlTextWriterTag.Img);
					htmlWriter.RenderEndTag();
				}
			}
			JToken obj5 = serverProcessedContent["links"];
			JObject val6 = (JObject)(object)((obj5 is JObject) ? obj5 : null);
			if (val6 != null)
			{
				foreach (JProperty item7 in val6.Properties())
				{
					htmlWriter.AddAttribute("data-sp-prop-name", item7.Name);
					htmlWriter.AddAttribute("href", ((object)item7.Value).ToString());
					htmlWriter.RenderBeginTag(HtmlTextWriterTag.A);
					htmlWriter.RenderEndTag();
				}
			}
			JObject val7 = (JObject)(ShouldProcessComponentDependency ? /*isinst with value type is only supported in some contexts*/: null);
			if (val7 == null)
			{
				return;
			}
			foreach (JProperty item8 in val7.Properties())
			{
				htmlWriter.AddAttribute("data-sp-prop-name", item8.Name);
				htmlWriter.AddAttribute("data-sp-component-dependency", ((object)item8.Value).ToString());
				htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
				htmlWriter.RenderEndTag();
			}
		}

		private static void RenderInnerHtml(JObject o, JObject webPartData, HtmlTextWriter htmlWriter)
		{
			string value = (string)o["webPartId"];
			htmlWriter.AddAttribute("data-sp-componentid", null);
			htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
			htmlWriter.Write(value);
			htmlWriter.RenderEndTag();
			JToken obj = webPartData["serverProcessedContent"];
			JObject val = (JObject)(object)((obj is JObject) ? obj : null);
			JToken obj2 = webPartData["htmlProperties"];
			JObject val2 = (JObject)(object)((obj2 is JObject) ? obj2 : null);
			htmlWriter.AddAttribute("data-sp-htmlproperties", null);
			htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
			if (val != null)
			{
				RenderServerProcessedContent(val, htmlWriter);
			}
			else if (val2 != null)
			{
				htmlWriter.Write(val2);
			}
			htmlWriter.RenderEndTag();
		}

		private static void RenderInnerHtml(JObject o, HtmlTextWriter htmlWriter)
		{
			string value = (string)o["innerHTML"];
			if (!string.IsNullOrEmpty(value))
			{
				htmlWriter.Write(value);
			}
		}

		private static void FlushHtml(JObject o, JObject webPartData, HtmlTextWriter htmlWriter)
		{
			htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
			RenderInnerHtml(o, webPartData, htmlWriter);
			htmlWriter.RenderEndTag();
		}

		private static void FlushHtml(JObject o, HtmlTextWriter htmlWriter)
		{
			CanvasControlType? canvasControlType = GetCanvasControlType((JToken)(object)o);
			htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
			if (!IsRichTextKillSwitchEnabled && CanvasControlType.RichTextEditor == canvasControlType)
			{
				htmlWriter.AddAttribute("data-sp-rte", null);
				htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
				RenderInnerHtml(o, htmlWriter);
				htmlWriter.RenderEndTag();
			}
			else
			{
				RenderInnerHtml(o, htmlWriter);
			}
			htmlWriter.RenderEndTag();
		}

		private static void FlushRte(string innerHtml, HtmlTextWriter htmlWriter)
		{
			htmlWriter.AddAttribute("data-sp-rte", null);
			htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
			if (!string.IsNullOrEmpty(innerHtml))
			{
				htmlWriter.Write(innerHtml);
			}
			htmlWriter.RenderEndTag();
		}

		private static void RenderHtml(string dataVersion, JObject webPartData, JObject o, HtmlTextWriter htmlWriter)
		{
			htmlWriter.AddAttribute("data-sp-canvasdataversion", GetCanvasDataVersion(o));
			o.Remove("webPartData");
			string value = ((JToken)o).ToString((Formatting)0, (JsonConverter[])(object)new JsonConverter[0]);
			htmlWriter.AddAttribute("data-sp-controldata", value, fEndode: true);
			htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
			htmlWriter.AddAttribute("data-sp-webpart", null);
			htmlWriter.AddAttribute("data-sp-webpartdataversion", dataVersion);
			string value2 = ((JToken)webPartData).ToString((Formatting)0, (JsonConverter[])(object)new JsonConverter[0]);
			htmlWriter.AddAttribute("data-sp-webpartdata", value2, fEndode: true);
			FlushHtml(o, webPartData, htmlWriter);
			htmlWriter.RenderEndTag();
		}

		private static void RenderWebPartData(JObject webPartData, JObject o, HtmlTextWriter htmlWriter)
		{
			string text = (string)webPartData["dataVersion"];
			if (Version.TryParse(text, out var result) && result.Major >= 1)
			{
				RenderHtml(text, webPartData, o, htmlWriter);
				return;
			}
			htmlWriter.AddAttribute("data-sp-canvasdataversion", GetCanvasDataVersion(o));
			string value = ((JToken)o).ToString((Formatting)0, (JsonConverter[])(object)new JsonConverter[0]);
			htmlWriter.AddAttribute("data-sp-controldata", value);
			FlushHtml(o, htmlWriter);
		}

		private static string GetCanvasDataVersion(JObject o)
		{
			string text = (string)o["dataVersion"];
			if (text == null)
			{
				text = "1.0";
			}
			return text;
		}

		private static void ProcessStartObject(JsonTextReader jsonReader, HtmlTextWriter htmlWriter)
		{
			htmlWriter.AddAttribute("data-sp-canvascontrol", null);
			string innerHtml = string.Empty;
			JObject val = JObject.Load((JsonReader)(object)jsonReader);
			JToken obj = val["webPartData"];
			JObject val2 = (JObject)(object)((obj is JObject) ? obj : null);
			if (val2 != null)
			{
				RenderWebPartData(val2, val, htmlWriter);
				return;
			}
			htmlWriter.AddAttribute("data-sp-canvasdataversion", GetCanvasDataVersion(val));
			if (!IsRemoveRtePropertyKillSwitchEnabled)
			{
				innerHtml = (string)val["innerHTML"];
				val.Remove("innerHTML");
			}
			string value = ((JToken)val).ToString((Formatting)0, (JsonConverter[])(object)new JsonConverter[0]);
			htmlWriter.AddAttribute("data-sp-controldata", value, fEndode: true);
			if (!IsRemoveRtePropertyKillSwitchEnabled)
			{
				CanvasControlType? canvasControlType = GetCanvasControlType((JToken)(object)val);
				htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
				if (CanvasControlType.RichTextEditor == canvasControlType)
				{
					FlushRte(innerHtml, htmlWriter);
				}
				htmlWriter.RenderEndTag();
			}
			else
			{
				FlushHtml(val, htmlWriter);
			}
		}

		public static string ToHtml(string json)
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Invalid comparison between Unknown and I4
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageContentSerializer.ToHtml", TaggingUtilities.ReserveTag(21313235u), TaggingUtilities.ReserveTag(21313236u), TaggingUtilities.ReserveTag(21313237u));
			using (new SPMonitoredScope("ContentSerializer.ToHtml", TraceSeverity.Medium, new SPExecutionTimeCounter()))
			{
				try
				{
					JsonTextReader val = new JsonTextReader((TextReader)new StringReader(json));
					try
					{
						StringBuilder stringBuilder = new StringBuilder((int)Math.Ceiling(1.45 * (double)json.Length));
						HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder), null);
						htmlTextWriter.NewLine = string.Empty;
						using (HtmlTextWriter htmlTextWriter2 = htmlTextWriter)
						{
							htmlTextWriter2.RenderBeginTag(HtmlTextWriterTag.Div);
							while (((JsonReader)val).Read())
							{
								JsonToken tokenType = ((JsonReader)val).TokenType;
								if ((int)tokenType == 1)
								{
									ProcessStartObject(val, htmlTextWriter2);
								}
							}
							htmlTextWriter2.RenderEndTag();
						}
						sPReliabilityMonitor.Success();
						return stringBuilder.ToString();
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (Exception ex)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21313238u), ex);
					throw;
				}
			}
		}

		private static void RichTextEditorSetInnerHtml(JObject o, IHtmlDivElement div)
		{
			string innerHtml = ((IElement)div).InnerHtml;
			o["innerHTML"] = JToken.op_Implicit(string.IsNullOrWhiteSpace(innerHtml) ? "" : innerHtml.Trim());
		}

		private static void LegacySetInnerHtml(JObject o, IHtmlDivElement div)
		{
			string innerHtml = ((IElement)div).InnerHtml;
			if (!string.IsNullOrWhiteSpace(innerHtml))
			{
				o["innerHTML"] = JToken.op_Implicit(innerHtml.Trim());
			}
		}

		private static JObject GetServerProcessedContent(IElement div)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected O, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected O, but got Unknown
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Expected O, but got Unknown
			JObject val = new JObject();
			JObject val2 = new JObject();
			JObject val3 = new JObject();
			JObject val4 = new JObject();
			JObject val5 = new JObject();
			JObject val6 = new JObject();
			JObject val7 = new JObject();
			bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexImageCustomMetadata);
			if (div != null)
			{
				foreach (IElement item in (IEnumerable<IElement>)((IParentNode)div).Children)
				{
					string tagName = item.TagName;
					if (string.Equals(tagName, "DIV", StringComparison.OrdinalIgnoreCase))
					{
						if (item.HasAttribute("data-sp-searchableplaintext"))
						{
							val3.Add(item.GetAttribute("data-sp-prop-name"), JToken.op_Implicit(((INode)item).TextContent));
						}
						else if (ShouldProcessComponentDependency && item.HasAttribute("data-sp-component-dependency"))
						{
							val7.Add(item.GetAttribute("data-sp-prop-name"), JToken.op_Implicit(item.GetAttribute("data-sp-component-dependency")));
						}
						else
						{
							val2.Add(item.GetAttribute("data-sp-prop-name"), JToken.op_Implicit(item.InnerHtml));
						}
					}
					else if (string.Equals(tagName, "A", StringComparison.OrdinalIgnoreCase))
					{
						val5.Add(item.GetAttribute("data-sp-prop-name"), JToken.op_Implicit(item.GetAttribute("href")));
					}
					else
					{
						if (!string.Equals(tagName, "IMG", StringComparison.OrdinalIgnoreCase))
						{
							continue;
						}
						string attribute = item.GetAttribute("data-sp-prop-name");
						val4.Add(attribute, JToken.op_Implicit(item.GetAttribute("src")));
						if (!flag)
						{
							continue;
						}
						JObject val8 = new JObject();
						foreach (IAttr item2 in (IEnumerable<IAttr>)item.Attributes)
						{
							if (item2.Name.StartsWith("data-sp-cust-"))
							{
								string text = item2.Name.Substring("data-sp-cust-".Length);
								val8.Add(text, JToken.op_Implicit(item2.Value));
							}
						}
						if (val8.Properties().FirstOrDefault() != null)
						{
							val6.Add(attribute, (JToken)(object)val8);
						}
					}
				}
			}
			val.Add("htmlStrings", (JToken)(object)val2);
			val.Add("searchablePlainTexts", (JToken)(object)val3);
			val.Add("imageSources", (JToken)(object)val4);
			val.Add("links", (JToken)(object)val5);
			if (ShouldProcessComponentDependency && val7.Properties().FirstOrDefault() != null)
			{
				val.Add("componentDependencies", (JToken)(object)val7);
			}
			if (flag && val6 != null && val6.Properties().FirstOrDefault() != null)
			{
				val.Add("customMetadata", (JToken)(object)val6);
			}
			return val;
		}

		private static void WriteJson(IHtmlDivElement div, JsonTextWriter jsonWriter)
		{
			string attribute = ((IElement)div).GetAttribute("data-sp-controldata");
			string attribute2 = ((IElement)div).GetAttribute("data-sp-canvasdataversion");
			JObject val;
			if (Version.TryParse(attribute2, out var result) && result.Major >= 1)
			{
				val = JObject.Parse(attribute);
				if (!IsRichTextKillSwitchEnabled)
				{
					CanvasControlType? canvasControlType = GetCanvasControlType((JToken)(object)val);
					IElement firstElementChild = ((IParentNode)div).FirstElementChild;
					IHtmlDivElement val2 = (IHtmlDivElement)(object)((firstElementChild is IHtmlDivElement) ? firstElementChild : null);
					if (CanvasControlType.WebPart == canvasControlType)
					{
						if (val2 != null && ((IElement)val2).HasAttribute("data-sp-webpart"))
						{
							JObject val3 = JObject.Parse(((IElement)val2).GetAttribute("data-sp-webpartdata"));
							JObject serverProcessedContent = GetServerProcessedContent(((IParentNode)val2).QuerySelector("[data-sp-htmlproperties]"));
							val3["serverProcessedContent"] = (JToken)(object)serverProcessedContent;
							val.Add("webPartData", (JToken)(object)val3);
						}
					}
					else if (CanvasControlType.RichTextEditor == canvasControlType)
					{
						RichTextEditorSetInnerHtml(val, val2 ?? div);
					}
				}
				else
				{
					IElement firstElementChild2 = ((IParentNode)div).FirstElementChild;
					IHtmlDivElement val4 = (IHtmlDivElement)(object)((firstElementChild2 is IHtmlDivElement) ? firstElementChild2 : null);
					if (val4 != null)
					{
						if (((IElement)val4).HasAttribute("data-sp-webpart"))
						{
							JObject val5 = JObject.Parse(((IElement)val4).GetAttribute("data-sp-webpartdata"));
							JObject serverProcessedContent2 = GetServerProcessedContent(((IParentNode)val4).QuerySelector("[data-sp-htmlproperties]"));
							val5["serverProcessedContent"] = (JToken)(object)serverProcessedContent2;
							val.Add("webPartData", (JToken)(object)val5);
						}
						else
						{
							string innerHtml = ((IElement)div).InnerHtml;
							val["innerHTML"] = JToken.op_Implicit(string.IsNullOrWhiteSpace(innerHtml) ? "" : innerHtml);
						}
					}
				}
			}
			else
			{
				val = JObject.Parse(HttpUtility.UrlDecode(attribute));
				CanvasControlType? canvasControlType2 = GetCanvasControlType((JToken)(object)val);
				if (!IsRichTextKillSwitchEnabled && CanvasControlType.RichTextEditor == canvasControlType2)
				{
					RichTextEditorSetInnerHtml(val, div);
				}
				else
				{
					LegacySetInnerHtml(val, div);
				}
			}
			((JToken)val).WriteTo((JsonWriter)(object)jsonWriter, (JsonConverter[])(object)new JsonConverter[0]);
		}

		private static void WriteJson(IHtmlDocument document, JsonTextWriter jsonWriter)
		{
			((JsonWriter)jsonWriter).WriteStartArray();
			IElement firstElementChild = ((IParentNode)((IDocument)document).Body).FirstElementChild;
			if (firstElementChild != null)
			{
				foreach (IHtmlDivElement item in ((IEnumerable)((IParentNode)firstElementChild).Children).OfType<IHtmlDivElement>())
				{
					WriteJson(item, jsonWriter);
				}
			}
			((JsonWriter)jsonWriter).WriteEndArray();
		}

		public static string ToJson(string html)
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Expected O, but got Unknown
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Expected O, but got Unknown
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageContentSerializer.ToJson", TaggingUtilities.ReserveTag(21313239u), TaggingUtilities.ReserveTag(21313240u), TaggingUtilities.ReserveTag(21313241u));
			using (new SPMonitoredScope("ContentSerializer.ToJson", TraceSeverity.Medium, new SPExecutionTimeCounter()))
			{
				try
				{
					HtmlParser val = new HtmlParser();
					IHtmlDocument document = val.Parse(html);
					int capacity = (int)Math.Ceiling(0.65 * (double)html.Length);
					StringBuilder stringBuilder = new StringBuilder(capacity);
					JsonTextWriter val2 = new JsonTextWriter((TextWriter)new StringWriter(stringBuilder));
					try
					{
						WriteJson(document, val2);
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
					sPReliabilityMonitor.Success();
					return stringBuilder.ToString();
				}
				catch (Exception ex)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21313242u), ex);
					throw;
				}
			}
		}
	}

	private static readonly Guid ContentSerializer1KillSwitch = new Guid("{FF32E25F-9870-4BEA-BA7F-D6806639B7BA}");

	private static readonly Guid RichTextKillSwitch = new Guid("{6682CCEF-4C8B-4183-BFF4-B4B2B08182C5}");

	private static readonly Guid ComponentDependencyKillSwitch = new Guid("{732D9F3E-1DD6-48BC-82BA-A12AFCB49FAF}");

	private static readonly Guid RemoveRtePropertyKillSwitch = new Guid("{30499CAD-AD86-4715-AD80-89473B878B7E}");

	private static bool ShouldProcessComponentDependency => !SPKillSwitch.IsActivated(ComponentDependencyKillSwitch, "3/13/2018", "Serialize component dependency");

	private static bool IsContentSerializer1Enabled
	{
		get
		{
			if (!SPKillSwitch.IsActivated(ContentSerializer1KillSwitch, "1/24/2016", "Use old ContentSerializer."))
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CanvasJsonTransport);
			}
			return false;
		}
	}

	private static bool IsRemoveRtePropertyKillSwitchEnabled => SPKillSwitch.IsActivated(RemoveRtePropertyKillSwitch, "3/30/2018", "Remove InnerHtml property from Canvas control data");

	private static bool IsRichTextKillSwitchEnabled => SPKillSwitch.IsActivated(RichTextKillSwitch, "10/10/2017", "RichText Html Format Update");

	public static string ToHtml(string json)
	{
		if (!IsContentSerializer1Enabled)
		{
			return LegacyContentSerializer.ToHtml(json);
		}
		return ContentSerializerV1.ToHtml(json);
	}

	internal static string ToHtmlV1(string json)
	{
		return ContentSerializerV1.ToHtml(json);
	}

	public static string ToJson(string html)
	{
		if (!IsContentSerializer1Enabled)
		{
			return LegacyContentSerializer.ToJson(html);
		}
		return ContentSerializerV1.ToJson(html);
	}
}
