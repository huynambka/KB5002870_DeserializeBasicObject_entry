using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001098 RID: 4248
	public class SPClientWebPartRenderer : IClientWebPartRenderer
	{
		// Token: 0x0600AB76 RID: 43894 RVA: 0x0044EBE8 File Offset: 0x0044CDE8
		public string Render(ClientWebPart clientWebPart, Dictionary<string, string> properties)
		{
			if (properties.Count > 0)
			{
				this.ValidateAndAddProperties(clientWebPart, properties);
			}
			StringWriter stringWriter = new StringWriter();
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			clientWebPart.StandaloneRender(htmlTextWriter);
			return stringWriter.ToString();
		}

		// Token: 0x0600AB77 RID: 43895 RVA: 0x0044EC20 File Offset: 0x0044CE20
		private void ValidateAndAddProperties(ClientWebPart clientWebPart, Dictionary<string, string> properties)
		{
			Dictionary<string, SPClientWebPartElement.ClientWebPartPropertyMetadata> propertiesMetadata = clientWebPart.ClientWebPartElement.PropertiesMetadata;
			ClientWebPartPropertyCollection properties2 = clientWebPart.Properties;
			foreach (KeyValuePair<string, string> keyValuePair in properties)
			{
				if (SPClientWebPartRenderer.IsSpecialProperty(keyValuePair.Key))
				{
					this.HandleSpecialProperty(clientWebPart, keyValuePair.Key, keyValuePair.Value);
				}
				else if (SPClientWebPartRenderer.IsPropertyValid(keyValuePair, propertiesMetadata))
				{
					properties2.Add(new ClientWebPartProperty(clientWebPart, keyValuePair.Key, keyValuePair.Value));
				}
			}
		}

		// Token: 0x0600AB78 RID: 43896 RVA: 0x0044ECC4 File Offset: 0x0044CEC4
		private static bool IsSpecialProperty(string name)
		{
			return SPClientWebPartRenderer.SpecialPropertyNames.Contains(name.ToLower());
		}

		// Token: 0x0600AB79 RID: 43897 RVA: 0x0044EDB4 File Offset: 0x0044CFB4
		private void HandleSpecialProperty(ClientWebPart clientWebPart, string name, string value)
		{
			string text = name.ToLower();
			string text2;
			if ((text2 = text) != null)
			{
				if (!(text2 == "instanceid"))
				{
					if (text2 == "width")
					{
						SPClientWebPartRenderer.ParseAndSetProperty<int>(value, new SPClientWebPartRenderer.TryParseHandler<int>(int.TryParse), delegate(int width)
						{
							if (!this.isAutofit)
							{
								clientWebPart.Width = width;
							}
						});
						return;
					}
					if (text2 == "height")
					{
						SPClientWebPartRenderer.ParseAndSetProperty<int>(value, new SPClientWebPartRenderer.TryParseHandler<int>(int.TryParse), delegate(int height)
						{
							clientWebPart.Height = height;
						});
						return;
					}
					if (text2 == "editmode")
					{
						SPClientWebPartRenderer.ParseAndSetProperty<string>(value, delegate(string str1, out string str2)
						{
							str2 = str1;
							return true;
						}, delegate(string isEditModeString)
						{
							clientWebPart.OverrideEditMode(isEditModeString.Equals("1"));
						});
						return;
					}
					if (text2 == "autofit")
					{
						SPClientWebPartRenderer.ParseAndSetProperty<bool>(value, new SPClientWebPartRenderer.TryParseHandler<bool>(bool.TryParse), delegate(bool isAutofit)
						{
							if (isAutofit)
							{
								clientWebPart.Width = Unit.Percentage(100.0);
								this.isAutofit = true;
							}
						});
						return;
					}
				}
				else
				{
					if (!SPKillSwitch.IsActivated(SPClientWebPartRenderer.InstanceIdAsSpecialPropertyKillSwitch, "12/18/2017", "Parse instanceId as special property"))
					{
						SPClientWebPartRenderer.ParseAndSetProperty<string>(value, delegate(string strin, out string strout)
						{
							Guid guid;
							if (!Guid.TryParse(strin, out guid))
							{
								strout = "";
								ULS.SendTraceTag(34420484U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientWebPartRenderer.HandleSpecialProperty] Web part instance ID '{0}' is not a valid Guid.", new object[] { strin });
							}
							else
							{
								strout = Utility.StorageKeyToID(guid);
							}
							return true;
						}, delegate(string instanceId)
						{
							clientWebPart.ID = instanceId;
						});
						return;
					}
					return;
				}
			}
			ULS.SendTraceTag(19752841U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientWebPartRenderer.HandleSpecialProperty] Property with name '{0}' couldn't be handled.", new object[] { name });
			throw new ArgumentException(string.Format("'{0}' is not a special property", name), "name");
		}

		// Token: 0x0600AB7A RID: 43898 RVA: 0x0044EF80 File Offset: 0x0044D180
		private static void ParseAndSetProperty<T>(string value, SPClientWebPartRenderer.TryParseHandler<T> parser, Action<T> propertySetter)
		{
			T t;
			if (parser(value, out t))
			{
				propertySetter(t);
				return;
			}
			ULS.SendTraceTag(19752842U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientWebPartRenderer.ParseAndSetProperty] Couldn't parse value '{0}' to type '{1}'.", new object[]
			{
				value,
				typeof(T).ToString()
			});
			throw new Exception();
		}

		// Token: 0x0600AB7B RID: 43899 RVA: 0x0044EFDC File Offset: 0x0044D1DC
		private static bool IsPropertyValid(KeyValuePair<string, string> property, Dictionary<string, SPClientWebPartElement.ClientWebPartPropertyMetadata> propertiesMetadata)
		{
			SPClientWebPartElement.ClientWebPartPropertyMetadata clientWebPartPropertyMetadata;
			if (!propertiesMetadata.TryGetValue(property.Key, out clientWebPartPropertyMetadata))
			{
				ULS.SendTraceTag(19752843U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "[SPClientWebPartRenderer.IsPropertyValid] Property with name '{0}' doesn't exist.", new object[] { property.Key });
				return false;
			}
			if (!clientWebPartPropertyMetadata.TestIfPropertyValueValid(property.Value))
			{
				ULS.SendTraceTag(19752844U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "[SPClientWebPartRenderer.IsPropertyValid] Property with name '{0}' and value '{1}' is not valid.", new object[] { property.Key, property.Value });
				return false;
			}
			return true;
		}

		// Token: 0x04006243 RID: 25155
		internal const string InstanceIdPropertyName = "instanceid";

		// Token: 0x04006244 RID: 25156
		internal const string WidthPropertyName = "width";

		// Token: 0x04006245 RID: 25157
		internal const string HeightPropertyName = "height";

		// Token: 0x04006246 RID: 25158
		internal const string EditModePropertyName = "editmode";

		// Token: 0x04006247 RID: 25159
		internal const string AutofitPropertyName = "autofit";

		// Token: 0x04006248 RID: 25160
		private static readonly Guid InstanceIdAsSpecialPropertyKillSwitch = new Guid("da18bf62-31b7-4906-b75d-cc9d10a74e6b");

		// Token: 0x04006249 RID: 25161
		private static readonly ISet<string> SpecialPropertyNames = new HashSet<string> { "instanceid", "width", "height", "editmode", "autofit" };

		// Token: 0x0400624A RID: 25162
		private bool isAutofit;

		// Token: 0x02001099 RID: 4249
		// (Invoke) Token: 0x0600AB80 RID: 43904
		private delegate bool TryParseHandler<T>(string value, out T result);
	}
}
