using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003711 RID: 14097
	internal class MethodRuntime
	{
		// Token: 0x060209CD RID: 133581 RVA: 0x00B53B88 File Offset: 0x00B51D88
		protected MethodRuntime()
		{
		}

		// Token: 0x1700A62B RID: 42539
		// (get) Token: 0x060209CE RID: 133582 RVA: 0x00B53B90 File Offset: 0x00B51D90
		public static MethodRuntime Instance
		{
			get
			{
				if (MethodRuntime.instance == null)
				{
					lock (MethodRuntime.sync)
					{
						if (MethodRuntime.instance == null)
						{
							MethodRuntime.instance = new MethodRuntime();
						}
					}
				}
				return MethodRuntime.instance;
			}
		}

		// Token: 0x060209CF RID: 133583 RVA: 0x00B53BE8 File Offset: 0x00B51DE8
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		public IFilterCollection GetFilters(IMethod thisMethod, IMethodInstance methodInstance)
		{
			IFilterDescriptorCollection filterDescriptors = thisMethod.GetFilterDescriptors();
			Microsoft.SharePoint.BusinessData.Runtime.FilterCollection filterCollection = new Microsoft.SharePoint.BusinessData.Runtime.FilterCollection();
			foreach (IFilterDescriptor filterDescriptor in filterDescriptors)
			{
				if (filterDescriptor.FilterType.IsSubclassOf(typeof(UserInputFilter)) || filterDescriptor.Type == FilterType.InputOutput || filterDescriptor.Type == FilterType.Output || filterDescriptor.Type == FilterType.Batching || filterDescriptor.Type == FilterType.BatchingTermination)
				{
					FilterBase filterBase = null;
					try
					{
						filterBase = (FilterBase)Activator.CreateInstance(filterDescriptor.FilterType, new object[] { filterDescriptor, methodInstance });
					}
					catch (TargetInvocationException ex)
					{
						if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
						{
							PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating Filter Type: " + filterDescriptor.FilterType.AssemblyQualifiedName, new object[0]);
							Exception ex2 = ex;
							int num = 1;
							while (ex2 != null)
							{
								PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ", new object[0]);
								PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString(), new object[0]);
								ex2 = ex2.InnerException;
								num++;
							}
						}
						throw ex.InnerException;
					}
					filterCollection.Add(filterBase);
				}
			}
			return filterCollection;
		}

		// Token: 0x060209D0 RID: 133584 RVA: 0x00B53D78 File Offset: 0x00B51F78
		public object[] CreateDefaultParameterInstances(IMethod thisMethod, IMethodInstance forMethodInstance)
		{
			if (forMethodInstance == null)
			{
				throw new ArgumentNullException("forMethodInstance");
			}
			if (forMethodInstance.GetMethod().Id == thisMethod.Id)
			{
				IMethodInternal methodInternal = thisMethod as IMethodInternal;
				IParameterCollection parameters = thisMethod.GetParameters();
				return methodInternal.CreateDefaultParameterInstancesInternal(forMethodInstance, parameters);
			}
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Method_cs0"), "forMethodInstance");
		}

		// Token: 0x060209D1 RID: 133585 RVA: 0x00B53DDC File Offset: 0x00B51FDC
		public object[] CreateDefaultParameterInstancesInternal(IMethod thisMethod, IMethodInstance forMethodInstance, IParameterCollection parameters)
		{
			parameters = thisMethod.GetParameters();
			object[] array = new object[parameters.Count];
			int num = 0;
			IParameter parameter = null;
			foreach (IParameter parameter2 in parameters)
			{
				if (parameter2.Direction == DirectionType.Out || parameter2.Direction == DirectionType.Return)
				{
					array[(int)parameter2.OrdinalNumber] = null;
				}
				else
				{
					IParameterInternal parameterInternal = parameter2 as IParameterInternal;
					array[(int)parameter2.OrdinalNumber] = parameterInternal.CreateDefaultInstanceInternal(forMethodInstance);
				}
				if (parameter2.Direction == DirectionType.Return)
				{
					num++;
					parameter = parameter2;
				}
			}
			if (num > 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Parameter_MultipleReturnParameters_AtRuntime"), new object[]
				{
					thisMethod.Name,
					thisMethod.GetDataClass().Name,
					thisMethod.GetDataClass().Namespace
				}), parameter, "DirectionType", ExceptionHelper.Instance);
			}
			return array;
		}

		// Token: 0x060209D2 RID: 133586 RVA: 0x00B53EE0 File Offset: 0x00B520E0
		public IParameterCollection GetNonReturnParameters(IMethod @this)
		{
			ParameterCollection parameterCollection = new ParameterCollection();
			foreach (IParameter parameter in @this.GetParameters())
			{
				if (parameter.Direction != DirectionType.Return && parameter.Direction != DirectionType.Out)
				{
					parameterCollection.Add(parameter);
				}
			}
			return parameterCollection;
		}

		// Token: 0x0401A9DF RID: 109023
		private static MethodRuntime instance;

		// Token: 0x0401A9E0 RID: 109024
		private static object sync = new object();
	}
}
