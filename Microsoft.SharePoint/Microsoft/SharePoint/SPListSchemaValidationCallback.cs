using System;
using System.Xml.Schema;

namespace Microsoft.SharePoint
{
	// Token: 0x02001523 RID: 5411
	internal class SPListSchemaValidationCallback
	{
		// Token: 0x0600DD85 RID: 56709 RVA: 0x00572A8F File Offset: 0x00570C8F
		public SPListSchemaValidationCallback(SPListCreationInformation parameters)
		{
			this.m_parameters = parameters;
		}

		// Token: 0x0600DD86 RID: 56710 RVA: 0x00572AA0 File Offset: 0x00570CA0
		internal void XmlValidationCallback(object sender, ValidationEventArgs evtargs)
		{
			XmlSchemaException exception = evtargs.Exception;
			string text;
			if (exception != null)
			{
				text = SPResource.GetString("FeatureFailedValidationWithDetails", new object[]
				{
					this.m_parameters.TemplateFeatureId,
					"(custom schema)",
					exception.LineNumber,
					exception.LinePosition
				}) + ":\n" + evtargs.Message;
			}
			else
			{
				text = SPResource.GetString("FeatureFailedValidation", new object[]
				{
					this.m_parameters.TemplateFeatureId,
					"(custom schema)"
				}) + ":\n" + evtargs.Message;
			}
			throw new XmlSchemaException(text, exception);
		}

		// Token: 0x04008B73 RID: 35699
		private SPListCreationInformation m_parameters;
	}
}
