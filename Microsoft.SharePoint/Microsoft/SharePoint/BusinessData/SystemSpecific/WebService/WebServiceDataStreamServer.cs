using System;
using System.Collections;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService
{
	// Token: 0x020037C3 RID: 14275
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal class WebServiceDataStreamServer : DataStreamServer
	{
		// Token: 0x060210BF RID: 135359 RVA: 0x00B793E0 File Offset: 0x00B775E0
		public WebServiceDataStreamServer()
		{
			this.writer = XmlWriter.Create(this, new XmlWriterSettings
			{
				CheckCharacters = false,
				Indent = false,
				NewLineHandling = NewLineHandling.None,
				NewLineOnAttributes = false,
				OmitXmlDeclaration = true,
				CloseOutput = false
			});
			this.writer.WriteStartDocument();
			this.writer.WriteStartElement("R");
			this.data = null;
			this.parameter = null;
			this.parameterIndex = -1;
			this.indexOfCollection = -1;
		}

		// Token: 0x060210C0 RID: 135360 RVA: 0x00B79467 File Offset: 0x00B77667
		public override void SetStreamData(object[] inputData, IParameterCollection p)
		{
			this.data = inputData;
			this.parameter = p;
		}

		// Token: 0x060210C1 RID: 135361 RVA: 0x00B79478 File Offset: 0x00B77678
		private bool PushCurrentValue()
		{
			if (this.parameterIndex == -1)
			{
				return false;
			}
			if (this.parameterIndex >= this.parameter.Count)
			{
				return true;
			}
			if (this.indexOfCollection <= -1)
			{
				this.xs.Serialize(this.writer, this.data[this.parameterIndex]);
				return false;
			}
			IList list = (IList)this.data[this.parameterIndex];
			if (this.indexOfCollection < list.Count)
			{
				object obj = list[this.indexOfCollection];
				this.xs.Serialize(this.writer, obj);
				this.indexOfCollection++;
				return this.indexOfCollection < list.Count;
			}
			return false;
		}

		// Token: 0x060210C2 RID: 135362 RVA: 0x00B79530 File Offset: 0x00B77730
		protected override void CheckBuffer()
		{
			if (this.parameterIndex < this.parameter.Count)
			{
				while (!this.PushCurrentValue())
				{
					this.parameterIndex++;
					if (this.parameterIndex < this.parameter.Count)
					{
						IParameter parameter = this.parameter[this.parameterIndex];
						ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
						if (this.parameterIndex == this.parameter.Count - 1 && rootTypeDescriptor.IsCollection)
						{
							this.td = RuntimeHelper.Instance.GetFirstItem<ITypeDescriptor>(rootTypeDescriptor.GetChildTypeDescriptors());
							this.indexOfCollection = 0;
						}
						else
						{
							this.td = rootTypeDescriptor;
							this.indexOfCollection = -1;
						}
						this.xs = new XmlSerializer(parameter.TypeReflector.GetDotNetType(this.td));
					}
					else
					{
						this.writer.WriteEndElement();
						this.writer.WriteEndDocument();
						this.writer.Flush();
						this.writer.Close();
					}
					if (this.parameterIndex != 0)
					{
						break;
					}
				}
			}
		}

		// Token: 0x0401AC8A RID: 109706
		private object[] data;

		// Token: 0x0401AC8B RID: 109707
		private IParameterCollection parameter;

		// Token: 0x0401AC8C RID: 109708
		private int parameterIndex;

		// Token: 0x0401AC8D RID: 109709
		private int indexOfCollection;

		// Token: 0x0401AC8E RID: 109710
		private XmlWriter writer;

		// Token: 0x0401AC8F RID: 109711
		private XmlSerializer xs;

		// Token: 0x0401AC90 RID: 109712
		private ITypeDescriptor td;
	}
}
