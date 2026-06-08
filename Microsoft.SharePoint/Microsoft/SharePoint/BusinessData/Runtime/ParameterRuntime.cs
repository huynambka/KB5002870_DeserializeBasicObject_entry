using System;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003717 RID: 14103
	internal class ParameterRuntime
	{
		// Token: 0x060209EE RID: 133614 RVA: 0x00B544B6 File Offset: 0x00B526B6
		protected ParameterRuntime()
		{
		}

		// Token: 0x1700A634 RID: 42548
		// (get) Token: 0x060209EF RID: 133615 RVA: 0x00B544C0 File Offset: 0x00B526C0
		public static ParameterRuntime Instance
		{
			get
			{
				if (ParameterRuntime.instance == null)
				{
					lock (ParameterRuntime.sync)
					{
						if (ParameterRuntime.instance == null)
						{
							ParameterRuntime.instance = new ParameterRuntime();
						}
					}
				}
				return ParameterRuntime.instance;
			}
		}

		// Token: 0x060209F0 RID: 133616 RVA: 0x00B54518 File Offset: 0x00B52718
		public object CreateDefaultInstance(IParameter thisParameter, IMethodInstance forMethodInstance)
		{
			if (forMethodInstance == null)
			{
				throw new ArgumentNullException("forMethodInstance");
			}
			if (thisParameter.Direction == DirectionType.Out || thisParameter.Direction == DirectionType.Return)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Parameter_cs0"));
			}
			if (forMethodInstance.GetMethod().Id == thisParameter.GetMethod().Id)
			{
				return ((IParameterInternal)thisParameter).CreateDefaultInstanceInternal(forMethodInstance);
			}
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Parameter_cs1"), "forMethodInstance");
		}

		// Token: 0x060209F1 RID: 133617 RVA: 0x00B54598 File Offset: 0x00B52798
		public object CreateDefaultInstanceInternal(IParameter thisParameter, IMethodInstance forMethodInstance)
		{
			ITypeReflector typeReflector = thisParameter.TypeReflector;
			RuleInterpretingTypeReflector ruleInterpretingTypeReflector = typeReflector as RuleInterpretingTypeReflector;
			object obj;
			if (ruleInterpretingTypeReflector != null)
			{
				obj = ruleInterpretingTypeReflector.InternalTypeReflector.Instantiate(thisParameter.GetRootTypeDescriptor(), forMethodInstance);
			}
			else
			{
				obj = typeReflector.Instantiate(thisParameter.GetRootTypeDescriptor(), forMethodInstance);
			}
			return obj;
		}

		// Token: 0x0401A9E4 RID: 109028
		private static ParameterRuntime instance;

		// Token: 0x0401A9E5 RID: 109029
		private static object sync = new object();
	}
}
