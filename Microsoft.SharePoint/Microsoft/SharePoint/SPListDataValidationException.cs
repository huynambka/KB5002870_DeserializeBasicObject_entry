using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013A1 RID: 5025
	[ClientCallableType(Name = "ListDataValidationExceptionValue", ServerTypeId = "356fe248-721a-4adf-af96-20822bc5476e", ValueObject = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class SPListDataValidationException : SPException
	{
		// Token: 0x0600C929 RID: 51497 RVA: 0x00507028 File Offset: 0x00505228
		protected SPListDataValidationException(SerializationInfo serializationInfo, StreamingContext context)
			: base(serializationInfo, context)
		{
			this.m_fieldFailures = (SPListDataValidationException.SPFailure[])serializationInfo.GetValue("spldvFieldFailures", typeof(SPListDataValidationException.SPFailure[]));
			this.m_itemFailure = (SPListDataValidationException.SPFailure)serializationInfo.GetValue("spldvItemFailure", typeof(SPListDataValidationException.SPFailure));
		}

		// Token: 0x0600C92A RID: 51498 RVA: 0x0050707D File Offset: 0x0050527D
		internal SPListDataValidationException(SPList list, int errorCode, object[,] failureInfo)
			: base(SPResource.GetString("ListDataValidationFailed", new object[0]), errorCode)
		{
			this.CreateValidationFailuresFromCallbackData(list, failureInfo);
		}

		// Token: 0x0600C92B RID: 51499 RVA: 0x005070A0 File Offset: 0x005052A0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext context)
		{
			if (serializationInfo == null)
			{
				throw new ArgumentNullException("serializationInfo");
			}
			base.GetObjectData(serializationInfo, context);
			serializationInfo.AddValue("spldvFieldFailures", this.m_fieldFailures, typeof(SPListDataValidationException.SPFailure[]));
			serializationInfo.AddValue("spldvItemFailure", this.m_itemFailure, typeof(SPListDataValidationException.SPFailure));
		}

		// Token: 0x17003CDF RID: 15583
		// (get) Token: 0x0600C92C RID: 51500 RVA: 0x005070F9 File Offset: 0x005052F9
		public ICollection<SPListDataValidationException.SPFailure> FieldFailures
		{
			get
			{
				return this.m_fieldFailures;
			}
		}

		// Token: 0x17003CE0 RID: 15584
		// (get) Token: 0x0600C92D RID: 51501 RVA: 0x00507101 File Offset: 0x00505301
		[ClientCallable(Name = "FieldFailures")]
		internal IList<SPListDataValidationException.SPFailure> FieldFailures_Client
		{
			get
			{
				return this.m_fieldFailures;
			}
		}

		// Token: 0x17003CE1 RID: 15585
		// (get) Token: 0x0600C92E RID: 51502 RVA: 0x00507109 File Offset: 0x00505309
		[ClientCallable]
		public SPListDataValidationException.SPFailure ItemFailure
		{
			get
			{
				return this.m_itemFailure;
			}
		}

		// Token: 0x0600C92F RID: 51503 RVA: 0x00507114 File Offset: 0x00505314
		private static SPListDataValidationException.SPValidationType GetValidationType(uint flags)
		{
			return (SPListDataValidationException.SPValidationType)(15U & flags);
		}

		// Token: 0x0600C930 RID: 51504 RVA: 0x00507128 File Offset: 0x00505328
		private static SPListDataValidationException.SPReason GetFailureReason(uint flags)
		{
			return (SPListDataValidationException.SPReason)((240U & flags) >> 4);
		}

		// Token: 0x0600C931 RID: 51505 RVA: 0x00507140 File Offset: 0x00505340
		private static bool IsFieldValidationFailure(SPListDataValidationException.SPValidationType type)
		{
			switch (type)
			{
			case SPListDataValidationException.SPValidationType.UserFormulaField:
			case SPListDataValidationException.SPValidationType.RequiredField:
			case SPListDataValidationException.SPValidationType.ChoiceField:
			case SPListDataValidationException.SPValidationType.MinMaxField:
			case SPListDataValidationException.SPValidationType.TextField:
				return true;
			}
			return false;
		}

		// Token: 0x0600C932 RID: 51506 RVA: 0x00507174 File Offset: 0x00505374
		internal void CreateValidationFailuresFromCallbackData(SPList list, object[,] failureInfo)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			SPFieldCollection fields = list.Fields;
			if (failureInfo == null)
			{
				return;
			}
			if (failureInfo.Rank != 2)
			{
				return;
			}
			int length = failureInfo.GetLength(0);
			if (length != 3)
			{
				return;
			}
			while (num < failureInfo.GetLength(1) && failureInfo[2, num] != null)
			{
				uint num4 = (uint)failureInfo[2, num];
				if (SPListDataValidationException.IsFieldValidationFailure(SPListDataValidationException.GetValidationType(num4)))
				{
					num2++;
				}
				num++;
			}
			if (num == 0)
			{
				return;
			}
			if (num2 > 0)
			{
				this.m_fieldFailures = new SPListDataValidationException.SPFailure[num2];
			}
			for (int i = 0; i < num; i++)
			{
				string text = failureInfo[0, i] as string;
				string text2 = failureInfo[1, i] as string;
				uint num4 = (uint)failureInfo[2, i];
				SPListDataValidationException.SPReason failureReason = SPListDataValidationException.GetFailureReason(num4);
				SPListDataValidationException.SPValidationType validationType = SPListDataValidationException.GetValidationType(num4);
				if (SPListDataValidationException.IsFieldValidationFailure(validationType))
				{
					string text3;
					try
					{
						SPField fieldByInternalName = fields.GetFieldByInternalName(text);
						text3 = fieldByInternalName.Title;
					}
					catch (ArgumentException)
					{
						text3 = null;
					}
					this.m_fieldFailures[num3++] = new SPListDataValidationException.SPFailure(validationType, failureReason, text, text3, text2);
				}
				else
				{
					ULS.ShipAssertTag(942699314U, ULSCat.msoulscat_WSS_General, null == this.m_itemFailure, "There can be only a single item validation failure.", new object[0]);
					string text3 = list.Title;
					this.m_itemFailure = new SPListDataValidationException.SPFailure(validationType, failureReason, text, text3, text2);
				}
			}
		}

		// Token: 0x040081E7 RID: 33255
		private const uint FlagMaskValidationType = 15U;

		// Token: 0x040081E8 RID: 33256
		private const uint FlagMaskFailureReason = 240U;

		// Token: 0x040081E9 RID: 33257
		private const string FieldFailuresSerializationName = "spldvFieldFailures";

		// Token: 0x040081EA RID: 33258
		private const string ItemFailureSerializationName = "spldvItemFailure";

		// Token: 0x040081EB RID: 33259
		private SPListDataValidationException.SPFailure[] m_fieldFailures;

		// Token: 0x040081EC RID: 33260
		private SPListDataValidationException.SPFailure m_itemFailure;

		// Token: 0x020013A2 RID: 5026
		[ClientCallableType(Name = "ListDataValidationType")]
		public enum SPValidationType
		{
			// Token: 0x040081EE RID: 33262
			UserFormulaField,
			// Token: 0x040081EF RID: 33263
			UserFormulaItem,
			// Token: 0x040081F0 RID: 33264
			RequiredField,
			// Token: 0x040081F1 RID: 33265
			ChoiceField,
			// Token: 0x040081F2 RID: 33266
			MinMaxField,
			// Token: 0x040081F3 RID: 33267
			TextField
		}

		// Token: 0x020013A3 RID: 5027
		[ClientCallableType(Name = "ListDataValidationFailureReason")]
		public enum SPReason
		{
			// Token: 0x040081F5 RID: 33269
			DataFailure,
			// Token: 0x040081F6 RID: 33270
			FormulaError
		}

		// Token: 0x020013A4 RID: 5028
		private enum ValidationResultColumn
		{
			// Token: 0x040081F8 RID: 33272
			Name,
			// Token: 0x040081F9 RID: 33273
			Message,
			// Token: 0x040081FA RID: 33274
			ValidationFlags
		}

		// Token: 0x020013A5 RID: 5029
		[ClientCallableType(Name = "ListDataValidationFailure", ServerTypeId = "6e0bc783-53a2-4506-827f-135040524794", ValueObject = true)]
		public class SPFailure
		{
			// Token: 0x0600C933 RID: 51507 RVA: 0x005072E4 File Offset: 0x005054E4
			internal SPFailure(SPListDataValidationException.SPValidationType validationType, SPListDataValidationException.SPReason reason, string name, string displayName, string message)
			{
				this.m_validationType = validationType;
				this.m_name = name;
				this.m_displayName = displayName;
				this.m_reason = reason;
				this.m_message = message;
			}

			// Token: 0x17003CE2 RID: 15586
			// (get) Token: 0x0600C934 RID: 51508 RVA: 0x00507311 File Offset: 0x00505511
			[ClientCallable]
			public SPListDataValidationException.SPValidationType ValidationType
			{
				get
				{
					return this.m_validationType;
				}
			}

			// Token: 0x17003CE3 RID: 15587
			// (get) Token: 0x0600C935 RID: 51509 RVA: 0x00507319 File Offset: 0x00505519
			[ClientCallable]
			public SPListDataValidationException.SPReason Reason
			{
				get
				{
					return this.m_reason;
				}
			}

			// Token: 0x17003CE4 RID: 15588
			// (get) Token: 0x0600C936 RID: 51510 RVA: 0x00507321 File Offset: 0x00505521
			[ClientCallable]
			public string Name
			{
				get
				{
					return this.m_name;
				}
			}

			// Token: 0x17003CE5 RID: 15589
			// (get) Token: 0x0600C937 RID: 51511 RVA: 0x00507329 File Offset: 0x00505529
			[ClientCallable]
			public string DisplayName
			{
				get
				{
					return this.m_displayName;
				}
			}

			// Token: 0x17003CE6 RID: 15590
			// (get) Token: 0x0600C938 RID: 51512 RVA: 0x00507331 File Offset: 0x00505531
			[ClientCallable]
			public string Message
			{
				get
				{
					return this.m_message;
				}
			}

			// Token: 0x040081FB RID: 33275
			private SPListDataValidationException.SPValidationType m_validationType;

			// Token: 0x040081FC RID: 33276
			private string m_name;

			// Token: 0x040081FD RID: 33277
			private string m_displayName;

			// Token: 0x040081FE RID: 33278
			private SPListDataValidationException.SPReason m_reason;

			// Token: 0x040081FF RID: 33279
			private string m_message;
		}
	}
}
