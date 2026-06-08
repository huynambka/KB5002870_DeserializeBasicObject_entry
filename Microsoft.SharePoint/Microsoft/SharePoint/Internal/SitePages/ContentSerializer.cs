using System;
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

namespace Microsoft.SharePoint.Internal.SitePages
{
	// Token: 0x02001EE9 RID: 7913
	public static class ContentSerializer
	{
		// Token: 0x17005F04 RID: 24324
		// (get) Token: 0x06013A09 RID: 80393 RVA: 0x0079C3E0 File Offset: 0x0079A5E0
		private static bool ShouldProcessComponentDependency
		{
			get
			{
				return !SPKillSwitch.IsActivated(ContentSerializer.ComponentDependencyKillSwitch, "3/13/2018", "Serialize component dependency");
			}
		}

		// Token: 0x17005F05 RID: 24325
		// (get) Token: 0x06013A0A RID: 80394 RVA: 0x0079C3F9 File Offset: 0x0079A5F9
		private static bool IsContentSerializer1Enabled
		{
			get
			{
				return !SPKillSwitch.IsActivated(ContentSerializer.ContentSerializer1KillSwitch, "1/24/2016", "Use old ContentSerializer.") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CanvasJsonTransport);
			}
		}

		// Token: 0x17005F06 RID: 24326
		// (get) Token: 0x06013A0B RID: 80395 RVA: 0x0079C422 File Offset: 0x0079A622
		private static bool IsRemoveRtePropertyKillSwitchEnabled
		{
			get
			{
				return SPKillSwitch.IsActivated(ContentSerializer.RemoveRtePropertyKillSwitch, "3/30/2018", "Remove InnerHtml property from Canvas control data");
			}
		}

		// Token: 0x17005F07 RID: 24327
		// (get) Token: 0x06013A0C RID: 80396 RVA: 0x0079C438 File Offset: 0x0079A638
		private static bool IsRichTextKillSwitchEnabled
		{
			get
			{
				return SPKillSwitch.IsActivated(ContentSerializer.RichTextKillSwitch, "10/10/2017", "RichText Html Format Update");
			}
		}

		// Token: 0x06013A0D RID: 80397 RVA: 0x0079C44E File Offset: 0x0079A64E
		public static string ToHtml(string json)
		{
			if (!ContentSerializer.IsContentSerializer1Enabled)
			{
				return ContentSerializer.LegacyContentSerializer.ToHtml(json);
			}
			return ContentSerializer.ContentSerializerV1.ToHtml(json);
		}

		// Token: 0x06013A0E RID: 80398 RVA: 0x0079C464 File Offset: 0x0079A664
		internal static string ToHtmlV1(string json)
		{
			return ContentSerializer.ContentSerializerV1.ToHtml(json);
		}

		// Token: 0x06013A0F RID: 80399 RVA: 0x0079C46C File Offset: 0x0079A66C
		public static string ToJson(string html)
		{
			if (!ContentSerializer.IsContentSerializer1Enabled)
			{
				return ContentSerializer.LegacyContentSerializer.ToJson(html);
			}
			return ContentSerializer.ContentSerializerV1.ToJson(html);
		}

		// Token: 0x0400CC98 RID: 52376
		private static readonly Guid ContentSerializer1KillSwitch = new Guid("{FF32E25F-9870-4BEA-BA7F-D6806639B7BA}");

		// Token: 0x0400CC99 RID: 52377
		private static readonly Guid RichTextKillSwitch = new Guid("{6682CCEF-4C8B-4183-BFF4-B4B2B08182C5}");

		// Token: 0x0400CC9A RID: 52378
		private static readonly Guid ComponentDependencyKillSwitch = new Guid("{732D9F3E-1DD6-48BC-82BA-A12AFCB49FAF}");

		// Token: 0x0400CC9B RID: 52379
		private static readonly Guid RemoveRtePropertyKillSwitch = new Guid("{30499CAD-AD86-4715-AD80-89473B878B7E}");

		// Token: 0x02001EEA RID: 7914
		private static class LegacyContentSerializer
		{
			// Token: 0x06013A11 RID: 80401 RVA: 0x0079C4C0 File Offset: 0x0079A6C0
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
				string text2 = (string)o["innerHTML"];
				if (!string.IsNullOrEmpty(text2))
				{
					htmlWriter.Write(text2);
					return;
				}
				JObject jobject = o["webPartData"] as JObject;
				if (jobject != null)
				{
					string text3 = (string)jobject["htmlProperties"];
					if (!string.IsNullOrEmpty(text3))
					{
						htmlWriter.AddAttribute("data-sp-htmlproperties", string.Empty);
						htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
						htmlWriter.Write(text3);
						htmlWriter.RenderEndTag();
					}
				}
			}

			// Token: 0x06013A12 RID: 80402 RVA: 0x0079C57C File Offset: 0x0079A77C
			private static void ProcessStartObject(JsonTextReader jsonReader, HtmlTextWriter htmlWriter)
			{
				StringBuilder stringBuilder = new StringBuilder(1009);
				using (JsonTextWriter jsonTextWriter = new JsonTextWriter(new StringWriter(stringBuilder)))
				{
					JObject jobject = JObject.Load(jsonReader);
					jobject.WriteTo(jsonTextWriter, new JsonConverter[0]);
					htmlWriter.AddAttribute("data-sp-controldata", Uri.EscapeUriString(stringBuilder.ToString()));
					htmlWriter.AddAttribute("data-sp-canvascontrol", string.Empty);
					htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
					ContentSerializer.LegacyContentSerializer.RenderInnerHtml(jobject, htmlWriter);
				}
				htmlWriter.RenderEndTag();
			}

			// Token: 0x06013A13 RID: 80403 RVA: 0x0079C60C File Offset: 0x0079A80C
			public static string ToHtml(string json)
			{
				string text2;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SitePageContentSerializer.ToHtml", TaggingUtilities.ReserveTag(20517711U), TaggingUtilities.ReserveTag(20517712U), TaggingUtilities.ReserveTag(20517713U), SPLogType.Engagement, null))
				{
					using (new SPMonitoredScope("ContentSerializer.ToHtml", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
					{
						new SPExecutionTimeCounter()
					}))
					{
						try
						{
							string text = json;
							if (!SPKillSwitch.IsActivated(ContentSerializer.LegacyContentSerializer.skipJsonUrlDecodingKillSwitch, "11/11/2016", "Skip json url decoding."))
							{
								text = HttpUtility.UrlDecode(json);
							}
							using (JsonTextReader jsonTextReader = new JsonTextReader(new StringReader(text)))
							{
								StringBuilder stringBuilder = new StringBuilder((int)Math.Ceiling(1.45 * (double)text.Length));
								using (HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder), null)
								{
									NewLine = string.Empty
								})
								{
									htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Div);
									while (jsonTextReader.Read())
									{
										JsonToken tokenType = jsonTextReader.TokenType;
										if (tokenType == JsonToken.StartObject)
										{
											ContentSerializer.LegacyContentSerializer.ProcessStartObject(jsonTextReader, htmlTextWriter);
										}
									}
									htmlTextWriter.RenderEndTag();
								}
								spreliabilityMonitor.Success(null);
								text2 = stringBuilder.ToString();
							}
						}
						catch (Exception ex)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20517714U), ex, null);
							throw;
						}
					}
				}
				return text2;
			}

			// Token: 0x06013A14 RID: 80404 RVA: 0x0079C7D0 File Offset: 0x0079A9D0
			public static string ToJson(string html)
			{
				string text2;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SitePageContentSerializer.ToJson", TaggingUtilities.ReserveTag(20517715U), TaggingUtilities.ReserveTag(20517716U), TaggingUtilities.ReserveTag(20517717U), SPLogType.Engagement, null))
				{
					using (new SPMonitoredScope("ContentSerializer.ToJson", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
					{
						new SPExecutionTimeCounter()
					}))
					{
						try
						{
							HtmlParser htmlParser = new HtmlParser();
							IHtmlDocument htmlDocument = htmlParser.Parse(html);
							int num = (int)Math.Ceiling(0.65 * (double)html.Length);
							StringBuilder stringBuilder = new StringBuilder(num);
							using (JsonTextWriter jsonTextWriter = new JsonTextWriter(new StringWriter(stringBuilder)))
							{
								jsonTextWriter.WriteStartArray();
								IElement firstElementChild = htmlDocument.Body.FirstElementChild;
								if (firstElementChild != null)
								{
									foreach (IHtmlDivElement htmlDivElement in firstElementChild.Children.OfType<IHtmlDivElement>())
									{
										string text = HttpUtility.UrlDecode(htmlDivElement.GetAttribute("data-sp-controldata"));
										JObject jobject = JObject.Parse(text);
										string innerHtml = htmlDivElement.InnerHtml;
										if (!string.IsNullOrWhiteSpace(innerHtml))
										{
											jobject["innerHTML"] = innerHtml;
										}
										jobject.WriteTo(jsonTextWriter, new JsonConverter[0]);
									}
								}
								jsonTextWriter.WriteEndArray();
							}
							spreliabilityMonitor.Success(null);
							text2 = stringBuilder.ToString();
						}
						catch (Exception ex)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20517718U), ex, null);
							throw;
						}
					}
				}
				return text2;
			}

			// Token: 0x0400CC9C RID: 52380
			private const string ControlDataAttributeName = "data-sp-controldata";

			// Token: 0x0400CC9D RID: 52381
			private static Guid skipJsonUrlDecodingKillSwitch = new Guid("{3784B35B-6CE0-420D-8A54-48181FE69862}");
		}

		// Token: 0x02001EEB RID: 7915
		private static class ContentSerializerV1
		{
			// Token: 0x06013A16 RID: 80406 RVA: 0x0079C9EC File Offset: 0x0079ABEC
			private static ContentSerializer.ContentSerializerV1.CanvasControlType? GetCanvasControlType(JToken o)
			{
				int? num = o.Value<int?>("controlType");
				if (num == null)
				{
					return null;
				}
				return new ContentSerializer.ContentSerializerV1.CanvasControlType?((ContentSerializer.ContentSerializerV1.CanvasControlType)num.GetValueOrDefault());
			}

			// Token: 0x06013A17 RID: 80407 RVA: 0x0079CA24 File Offset: 0x0079AC24
			private static void RenderServerProcessedContent(JObject serverProcessedContent, HtmlTextWriter htmlWriter)
			{
				JObject jobject = serverProcessedContent["htmlStrings"] as JObject;
				if (jobject != null)
				{
					foreach (JProperty jproperty in jobject.Properties())
					{
						htmlWriter.AddAttribute("data-sp-prop-name", jproperty.Name);
						htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
						htmlWriter.Write(jproperty.Value.ToString());
						htmlWriter.RenderEndTag();
					}
				}
				bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexImageCustomMetadata);
				IDictionary<string, IDictionary<string, object>> dictionary = null;
				if (flag)
				{
					JObject jobject2 = serverProcessedContent["customMetadata"] as JObject;
					if (jobject2 != null)
					{
						dictionary = new Dictionary<string, IDictionary<string, object>>();
						foreach (JProperty jproperty2 in jobject2.Properties())
						{
							Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
							foreach (JToken jtoken in ((IEnumerable<JToken>)jproperty2.Value))
							{
								JProperty jproperty3 = (JProperty)jtoken;
								dictionary2.Add(jproperty3.Name, jproperty3.Value);
							}
							dictionary.Add(jproperty2.Name, dictionary2);
						}
					}
				}
				JObject jobject3 = serverProcessedContent["searchablePlainTexts"] as JObject;
				if (jobject3 != null)
				{
					foreach (JProperty jproperty4 in jobject3.Properties())
					{
						htmlWriter.AddAttribute("data-sp-prop-name", jproperty4.Name);
						htmlWriter.AddAttribute("data-sp-searchableplaintext", "true");
						htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
						htmlWriter.Write(jproperty4.Value.ToString());
						htmlWriter.RenderEndTag();
					}
				}
				JObject jobject4 = serverProcessedContent["imageSources"] as JObject;
				if (jobject4 != null)
				{
					foreach (JProperty jproperty5 in jobject4.Properties())
					{
						htmlWriter.AddAttribute("data-sp-prop-name", jproperty5.Name);
						htmlWriter.AddAttribute("src", jproperty5.Value.ToString());
						if (flag && dictionary != null && dictionary.ContainsKey(jproperty5.Name))
						{
							IDictionary<string, object> dictionary3 = dictionary[jproperty5.Name];
							foreach (KeyValuePair<string, object> keyValuePair in dictionary3)
							{
								string text = "data-sp-cust-" + keyValuePair.Key;
								htmlWriter.AddAttribute(text, keyValuePair.Value.ToString());
							}
						}
						htmlWriter.RenderBeginTag(HtmlTextWriterTag.Img);
						htmlWriter.RenderEndTag();
					}
				}
				JObject jobject5 = serverProcessedContent["links"] as JObject;
				if (jobject5 != null)
				{
					foreach (JProperty jproperty6 in jobject5.Properties())
					{
						htmlWriter.AddAttribute("data-sp-prop-name", jproperty6.Name);
						htmlWriter.AddAttribute("href", jproperty6.Value.ToString());
						htmlWriter.RenderBeginTag(HtmlTextWriterTag.A);
						htmlWriter.RenderEndTag();
					}
				}
				JObject jobject6 = (ContentSerializer.ShouldProcessComponentDependency ? (serverProcessedContent["componentDependencies"] as JObject) : null);
				if (jobject6 != null)
				{
					foreach (JProperty jproperty7 in jobject6.Properties())
					{
						htmlWriter.AddAttribute("data-sp-prop-name", jproperty7.Name);
						htmlWriter.AddAttribute("data-sp-component-dependency", jproperty7.Value.ToString());
						htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
						htmlWriter.RenderEndTag();
					}
				}
			}

			// Token: 0x06013A18 RID: 80408 RVA: 0x0079CE54 File Offset: 0x0079B054
			private static void RenderInnerHtml(JObject o, JObject webPartData, HtmlTextWriter htmlWriter)
			{
				string text = (string)o["webPartId"];
				htmlWriter.AddAttribute("data-sp-componentid", null);
				htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
				htmlWriter.Write(text);
				htmlWriter.RenderEndTag();
				JObject jobject = webPartData["serverProcessedContent"] as JObject;
				JObject jobject2 = webPartData["htmlProperties"] as JObject;
				htmlWriter.AddAttribute("data-sp-htmlproperties", null);
				htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
				if (jobject != null)
				{
					ContentSerializer.ContentSerializerV1.RenderServerProcessedContent(jobject, htmlWriter);
				}
				else if (jobject2 != null)
				{
					htmlWriter.Write(jobject2);
				}
				htmlWriter.RenderEndTag();
			}

			// Token: 0x06013A19 RID: 80409 RVA: 0x0079CEE8 File Offset: 0x0079B0E8
			private static void RenderInnerHtml(JObject o, HtmlTextWriter htmlWriter)
			{
				string text = (string)o["innerHTML"];
				if (!string.IsNullOrEmpty(text))
				{
					htmlWriter.Write(text);
				}
			}

			// Token: 0x06013A1A RID: 80410 RVA: 0x0079CF15 File Offset: 0x0079B115
			private static void FlushHtml(JObject o, JObject webPartData, HtmlTextWriter htmlWriter)
			{
				htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
				ContentSerializer.ContentSerializerV1.RenderInnerHtml(o, webPartData, htmlWriter);
				htmlWriter.RenderEndTag();
			}

			// Token: 0x06013A1B RID: 80411 RVA: 0x0079CF30 File Offset: 0x0079B130
			private static void FlushHtml(JObject o, HtmlTextWriter htmlWriter)
			{
				ContentSerializer.ContentSerializerV1.CanvasControlType? canvasControlType = ContentSerializer.ContentSerializerV1.GetCanvasControlType(o);
				htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
				if (!ContentSerializer.IsRichTextKillSwitchEnabled && ContentSerializer.ContentSerializerV1.CanvasControlType.RichTextEditor == canvasControlType)
				{
					htmlWriter.AddAttribute("data-sp-rte", null);
					htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
					ContentSerializer.ContentSerializerV1.RenderInnerHtml(o, htmlWriter);
					htmlWriter.RenderEndTag();
				}
				else
				{
					ContentSerializer.ContentSerializerV1.RenderInnerHtml(o, htmlWriter);
				}
				htmlWriter.RenderEndTag();
			}

			// Token: 0x06013A1C RID: 80412 RVA: 0x0079CF9B File Offset: 0x0079B19B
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

			// Token: 0x06013A1D RID: 80413 RVA: 0x0079CFC8 File Offset: 0x0079B1C8
			private static void RenderHtml(string dataVersion, JObject webPartData, JObject o, HtmlTextWriter htmlWriter)
			{
				htmlWriter.AddAttribute("data-sp-canvasdataversion", ContentSerializer.ContentSerializerV1.GetCanvasDataVersion(o));
				o.Remove("webPartData");
				string text = o.ToString(Formatting.None, new JsonConverter[0]);
				htmlWriter.AddAttribute("data-sp-controldata", text, true);
				htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
				htmlWriter.AddAttribute("data-sp-webpart", null);
				htmlWriter.AddAttribute("data-sp-webpartdataversion", dataVersion);
				string text2 = webPartData.ToString(Formatting.None, new JsonConverter[0]);
				htmlWriter.AddAttribute("data-sp-webpartdata", text2, true);
				ContentSerializer.ContentSerializerV1.FlushHtml(o, webPartData, htmlWriter);
				htmlWriter.RenderEndTag();
			}

			// Token: 0x06013A1E RID: 80414 RVA: 0x0079D058 File Offset: 0x0079B258
			private static void RenderWebPartData(JObject webPartData, JObject o, HtmlTextWriter htmlWriter)
			{
				string text = (string)webPartData["dataVersion"];
				Version version;
				if (Version.TryParse(text, out version) && version.Major >= 1)
				{
					ContentSerializer.ContentSerializerV1.RenderHtml(text, webPartData, o, htmlWriter);
					return;
				}
				htmlWriter.AddAttribute("data-sp-canvasdataversion", ContentSerializer.ContentSerializerV1.GetCanvasDataVersion(o));
				string text2 = o.ToString(Formatting.None, new JsonConverter[0]);
				htmlWriter.AddAttribute("data-sp-controldata", text2);
				ContentSerializer.ContentSerializerV1.FlushHtml(o, htmlWriter);
			}

			// Token: 0x06013A1F RID: 80415 RVA: 0x0079D0C8 File Offset: 0x0079B2C8
			private static string GetCanvasDataVersion(JObject o)
			{
				string text = (string)o["dataVersion"];
				if (text == null)
				{
					text = "1.0";
				}
				return text;
			}

			// Token: 0x06013A20 RID: 80416 RVA: 0x0079D0F0 File Offset: 0x0079B2F0
			private static void ProcessStartObject(JsonTextReader jsonReader, HtmlTextWriter htmlWriter)
			{
				htmlWriter.AddAttribute("data-sp-canvascontrol", null);
				string text = string.Empty;
				JObject jobject = JObject.Load(jsonReader);
				JObject jobject2 = jobject["webPartData"] as JObject;
				if (jobject2 != null)
				{
					ContentSerializer.ContentSerializerV1.RenderWebPartData(jobject2, jobject, htmlWriter);
					return;
				}
				htmlWriter.AddAttribute("data-sp-canvasdataversion", ContentSerializer.ContentSerializerV1.GetCanvasDataVersion(jobject));
				if (!ContentSerializer.IsRemoveRtePropertyKillSwitchEnabled)
				{
					text = (string)jobject["innerHTML"];
					jobject.Remove("innerHTML");
				}
				string text2 = jobject.ToString(Formatting.None, new JsonConverter[0]);
				htmlWriter.AddAttribute("data-sp-controldata", text2, true);
				if (!ContentSerializer.IsRemoveRtePropertyKillSwitchEnabled)
				{
					ContentSerializer.ContentSerializerV1.CanvasControlType? canvasControlType = ContentSerializer.ContentSerializerV1.GetCanvasControlType(jobject);
					htmlWriter.RenderBeginTag(HtmlTextWriterTag.Div);
					if (ContentSerializer.ContentSerializerV1.CanvasControlType.RichTextEditor == canvasControlType)
					{
						ContentSerializer.ContentSerializerV1.FlushRte(text, htmlWriter);
					}
					htmlWriter.RenderEndTag();
					return;
				}
				ContentSerializer.ContentSerializerV1.FlushHtml(jobject, htmlWriter);
			}

			// Token: 0x06013A21 RID: 80417 RVA: 0x0079D1CC File Offset: 0x0079B3CC
			public static string ToHtml(string json)
			{
				string text;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SitePageContentSerializer.ToHtml", TaggingUtilities.ReserveTag(21313235U), TaggingUtilities.ReserveTag(21313236U), TaggingUtilities.ReserveTag(21313237U), SPLogType.Engagement, null))
				{
					using (new SPMonitoredScope("ContentSerializer.ToHtml", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
					{
						new SPExecutionTimeCounter()
					}))
					{
						try
						{
							using (JsonTextReader jsonTextReader = new JsonTextReader(new StringReader(json)))
							{
								StringBuilder stringBuilder = new StringBuilder((int)Math.Ceiling(1.45 * (double)json.Length));
								using (HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder), null)
								{
									NewLine = string.Empty
								})
								{
									htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Div);
									while (jsonTextReader.Read())
									{
										JsonToken tokenType = jsonTextReader.TokenType;
										if (tokenType == JsonToken.StartObject)
										{
											ContentSerializer.ContentSerializerV1.ProcessStartObject(jsonTextReader, htmlTextWriter);
										}
									}
									htmlTextWriter.RenderEndTag();
								}
								spreliabilityMonitor.Success(null);
								text = stringBuilder.ToString();
							}
						}
						catch (Exception ex)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21313238U), ex, null);
							throw;
						}
					}
				}
				return text;
			}

			// Token: 0x06013A22 RID: 80418 RVA: 0x0079D330 File Offset: 0x0079B530
			private static void RichTextEditorSetInnerHtml(JObject o, IHtmlDivElement div)
			{
				string innerHtml = div.InnerHtml;
				o["innerHTML"] = (string.IsNullOrWhiteSpace(innerHtml) ? "" : innerHtml.Trim());
			}

			// Token: 0x06013A23 RID: 80419 RVA: 0x0079D36C File Offset: 0x0079B56C
			private static void LegacySetInnerHtml(JObject o, IHtmlDivElement div)
			{
				string innerHtml = div.InnerHtml;
				if (!string.IsNullOrWhiteSpace(innerHtml))
				{
					o["innerHTML"] = innerHtml.Trim();
				}
			}

			// Token: 0x06013A24 RID: 80420 RVA: 0x0079D3A0 File Offset: 0x0079B5A0
			private static JObject GetServerProcessedContent(IElement div)
			{
				JObject jobject = new JObject();
				JObject jobject2 = new JObject();
				JObject jobject3 = new JObject();
				JObject jobject4 = new JObject();
				JObject jobject5 = new JObject();
				JObject jobject6 = new JObject();
				JObject jobject7 = new JObject();
				bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexImageCustomMetadata);
				if (div != null)
				{
					foreach (IElement element in div.Children)
					{
						string tagName = element.TagName;
						if (string.Equals(tagName, "DIV", StringComparison.OrdinalIgnoreCase))
						{
							if (element.HasAttribute("data-sp-searchableplaintext"))
							{
								jobject3.Add(element.GetAttribute("data-sp-prop-name"), element.TextContent);
							}
							else if (ContentSerializer.ShouldProcessComponentDependency && element.HasAttribute("data-sp-component-dependency"))
							{
								jobject7.Add(element.GetAttribute("data-sp-prop-name"), element.GetAttribute("data-sp-component-dependency"));
							}
							else
							{
								jobject2.Add(element.GetAttribute("data-sp-prop-name"), element.InnerHtml);
							}
						}
						else if (string.Equals(tagName, "A", StringComparison.OrdinalIgnoreCase))
						{
							jobject5.Add(element.GetAttribute("data-sp-prop-name"), element.GetAttribute("href"));
						}
						else if (string.Equals(tagName, "IMG", StringComparison.OrdinalIgnoreCase))
						{
							string attribute = element.GetAttribute("data-sp-prop-name");
							jobject4.Add(attribute, element.GetAttribute("src"));
							if (flag)
							{
								JObject jobject8 = new JObject();
								foreach (IAttr attr in element.Attributes)
								{
									if (attr.Name.StartsWith("data-sp-cust-"))
									{
										string text = attr.Name.Substring("data-sp-cust-".Length);
										jobject8.Add(text, attr.Value);
									}
								}
								if (jobject8.Properties().FirstOrDefault<JProperty>() != null)
								{
									jobject6.Add(attribute, jobject8);
								}
							}
						}
					}
				}
				jobject.Add("htmlStrings", jobject2);
				jobject.Add("searchablePlainTexts", jobject3);
				jobject.Add("imageSources", jobject4);
				jobject.Add("links", jobject5);
				if (ContentSerializer.ShouldProcessComponentDependency && jobject7.Properties().FirstOrDefault<JProperty>() != null)
				{
					jobject.Add("componentDependencies", jobject7);
				}
				if (flag && jobject6 != null && jobject6.Properties().FirstOrDefault<JProperty>() != null)
				{
					jobject.Add("customMetadata", jobject6);
				}
				return jobject;
			}

			// Token: 0x06013A25 RID: 80421 RVA: 0x0079D684 File Offset: 0x0079B884
			private static void WriteJson(IHtmlDivElement div, JsonTextWriter jsonWriter)
			{
				string attribute = div.GetAttribute("data-sp-controldata");
				string attribute2 = div.GetAttribute("data-sp-canvasdataversion");
				Version version;
				JObject jobject;
				if (Version.TryParse(attribute2, out version) && version.Major >= 1)
				{
					jobject = JObject.Parse(attribute);
					if (!ContentSerializer.IsRichTextKillSwitchEnabled)
					{
						ContentSerializer.ContentSerializerV1.CanvasControlType? canvasControlType = ContentSerializer.ContentSerializerV1.GetCanvasControlType(jobject);
						IHtmlDivElement htmlDivElement = div.FirstElementChild as IHtmlDivElement;
						if (ContentSerializer.ContentSerializerV1.CanvasControlType.WebPart == canvasControlType)
						{
							if (htmlDivElement != null && htmlDivElement.HasAttribute("data-sp-webpart"))
							{
								JObject jobject2 = JObject.Parse(htmlDivElement.GetAttribute("data-sp-webpartdata"));
								JObject serverProcessedContent = ContentSerializer.ContentSerializerV1.GetServerProcessedContent(htmlDivElement.QuerySelector("[data-sp-htmlproperties]"));
								jobject2["serverProcessedContent"] = serverProcessedContent;
								jobject.Add("webPartData", jobject2);
							}
						}
						else if (ContentSerializer.ContentSerializerV1.CanvasControlType.RichTextEditor == canvasControlType)
						{
							ContentSerializer.ContentSerializerV1.RichTextEditorSetInnerHtml(jobject, htmlDivElement ?? div);
						}
					}
					else
					{
						IHtmlDivElement htmlDivElement2 = div.FirstElementChild as IHtmlDivElement;
						if (htmlDivElement2 != null)
						{
							if (htmlDivElement2.HasAttribute("data-sp-webpart"))
							{
								JObject jobject3 = JObject.Parse(htmlDivElement2.GetAttribute("data-sp-webpartdata"));
								JObject serverProcessedContent2 = ContentSerializer.ContentSerializerV1.GetServerProcessedContent(htmlDivElement2.QuerySelector("[data-sp-htmlproperties]"));
								jobject3["serverProcessedContent"] = serverProcessedContent2;
								jobject.Add("webPartData", jobject3);
							}
							else
							{
								string innerHtml = div.InnerHtml;
								jobject["innerHTML"] = (string.IsNullOrWhiteSpace(innerHtml) ? "" : innerHtml);
							}
						}
					}
				}
				else
				{
					jobject = JObject.Parse(HttpUtility.UrlDecode(attribute));
					ContentSerializer.ContentSerializerV1.CanvasControlType? canvasControlType2 = ContentSerializer.ContentSerializerV1.GetCanvasControlType(jobject);
					if (!ContentSerializer.IsRichTextKillSwitchEnabled && ContentSerializer.ContentSerializerV1.CanvasControlType.RichTextEditor == canvasControlType2)
					{
						ContentSerializer.ContentSerializerV1.RichTextEditorSetInnerHtml(jobject, div);
					}
					else
					{
						ContentSerializer.ContentSerializerV1.LegacySetInnerHtml(jobject, div);
					}
				}
				jobject.WriteTo(jsonWriter, new JsonConverter[0]);
			}

			// Token: 0x06013A26 RID: 80422 RVA: 0x0079D874 File Offset: 0x0079BA74
			private static void WriteJson(IHtmlDocument document, JsonTextWriter jsonWriter)
			{
				jsonWriter.WriteStartArray();
				IElement firstElementChild = document.Body.FirstElementChild;
				if (firstElementChild != null)
				{
					foreach (IHtmlDivElement htmlDivElement in firstElementChild.Children.OfType<IHtmlDivElement>())
					{
						ContentSerializer.ContentSerializerV1.WriteJson(htmlDivElement, jsonWriter);
					}
				}
				jsonWriter.WriteEndArray();
			}

			// Token: 0x06013A27 RID: 80423 RVA: 0x0079D8E4 File Offset: 0x0079BAE4
			public static string ToJson(string html)
			{
				string text;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SitePageContentSerializer.ToJson", TaggingUtilities.ReserveTag(21313239U), TaggingUtilities.ReserveTag(21313240U), TaggingUtilities.ReserveTag(21313241U), SPLogType.Engagement, null))
				{
					using (new SPMonitoredScope("ContentSerializer.ToJson", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
					{
						new SPExecutionTimeCounter()
					}))
					{
						try
						{
							HtmlParser htmlParser = new HtmlParser();
							IHtmlDocument htmlDocument = htmlParser.Parse(html);
							int num = (int)Math.Ceiling(0.65 * (double)html.Length);
							StringBuilder stringBuilder = new StringBuilder(num);
							using (JsonTextWriter jsonTextWriter = new JsonTextWriter(new StringWriter(stringBuilder)))
							{
								ContentSerializer.ContentSerializerV1.WriteJson(htmlDocument, jsonTextWriter);
							}
							spreliabilityMonitor.Success(null);
							text = stringBuilder.ToString();
						}
						catch (Exception ex)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21313242U), ex, null);
							throw;
						}
					}
				}
				return text;
			}

			// Token: 0x0400CC9E RID: 52382
			private const string ControlTypePropertyName = "controlType";

			// Token: 0x0400CC9F RID: 52383
			private const string InnerHTMLPropertyName = "innerHTML";

			// Token: 0x0400CCA0 RID: 52384
			private const string WebPartIdPropertyName = "webPartId";

			// Token: 0x0400CCA1 RID: 52385
			private const string WebPartDataPropertyName = "webPartData";

			// Token: 0x0400CCA2 RID: 52386
			private const string DataVersionPropertyName = "dataVersion";

			// Token: 0x0400CCA3 RID: 52387
			private const string WebPartHtmlPropertiesPropertyName = "htmlProperties";

			// Token: 0x0400CCA4 RID: 52388
			private const string ServerProcessedContentPropertyName = "serverProcessedContent";

			// Token: 0x0400CCA5 RID: 52389
			private const string HtmlStringsPropertyName = "htmlStrings";

			// Token: 0x0400CCA6 RID: 52390
			private const string SearchablePlainTextsPropertyName = "searchablePlainTexts";

			// Token: 0x0400CCA7 RID: 52391
			private const string ImageSourcesPropertyName = "imageSources";

			// Token: 0x0400CCA8 RID: 52392
			private const string CustomMetadataPropertyName = "customMetadata";

			// Token: 0x0400CCA9 RID: 52393
			private const string LinksPropertyName = "links";

			// Token: 0x0400CCAA RID: 52394
			private const string ComponentDependenciesPropertyName = "componentDependencies";

			// Token: 0x0400CCAB RID: 52395
			private const string ComponentDependencyAttributeName = "data-sp-component-dependency";

			// Token: 0x0400CCAC RID: 52396
			private const string CanvasControlAttributeName = "data-sp-canvascontrol";

			// Token: 0x0400CCAD RID: 52397
			private const string CanvasDataVersionAttributeName = "data-sp-canvasdataversion";

			// Token: 0x0400CCAE RID: 52398
			private const string ControlDataAttributeName = "data-sp-controldata";

			// Token: 0x0400CCAF RID: 52399
			private const string RichTextEditorAttributeName = "data-sp-rte";

			// Token: 0x0400CCB0 RID: 52400
			private const string ServerProcessedContentPropNameAttributeName = "data-sp-prop-name";

			// Token: 0x0400CCB1 RID: 52401
			private const string SearchablePlainTextAttributeName = "data-sp-searchableplaintext";

			// Token: 0x0400CCB2 RID: 52402
			private const string CustomDataNamePrefix = "data-sp-cust-";

			// Token: 0x02001EEC RID: 7916
			private enum CanvasControlType
			{
				// Token: 0x0400CCB4 RID: 52404
				WebPart = 3,
				// Token: 0x0400CCB5 RID: 52405
				RichTextEditor
			}
		}
	}
}
