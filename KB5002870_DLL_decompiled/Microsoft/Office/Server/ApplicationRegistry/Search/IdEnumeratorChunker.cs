using System;
using System.Reflection;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Search;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class IdEnumeratorChunker
{
	private MethodInstance idEnumerator;

	private LobSystemInstance lobSystemInstance;

	private LastIdFilter lastIdFilter;

	private IEntityInstanceEnumerator currentChunk;

	internal bool IsChunkable => lastIdFilter != null;

	internal IEntityInstanceEnumerator CurrentChunk => currentChunk;

	internal IdEnumeratorChunker(MethodInstance idEnumerator, LobSystemInstance lobSystemInstance)
	{
		if (idEnumerator == null)
		{
			throw new ArgumentNullException("idEnumerator");
		}
		if (idEnumerator.MethodInstanceType != MethodInstanceType.IdEnumerator)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8849), "idEnumerator");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		this.idEnumerator = idEnumerator;
		this.lobSystemInstance = lobSystemInstance;
		currentChunk = null;
		foreach (FilterDescriptor filterDescriptor in this.idEnumerator.GetMethod().GetFilterDescriptors())
		{
			if (!filterDescriptor.FilterType.Equals(typeof(LastIdFilter)))
			{
				continue;
			}
			try
			{
				lastIdFilter = (LastIdFilter)Activator.CreateInstance(filterDescriptor.FilterType, filterDescriptor, idEnumerator);
			}
			catch (TargetInvocationException ex)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925987895u, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating Filter Type: " + filterDescriptor.FilterType.AssemblyQualifiedName);
					Exception ex2 = ex;
					int num = 1;
					while (ex2 != null)
					{
						PortalLog.LogStringTag(925987896u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
						PortalLog.LogStringTag(925987897u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
						ex2 = ex2.InnerException;
						num = checked(num + 1);
					}
				}
				throw ex.InnerException;
			}
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			if (lastIdFilter != null)
			{
				PortalLog.LogStringTag(925987937u, ULSCat.msoulscat_SPS_BusinessData, "Instantiated LastIdFilter for IdEnumerator with Id '" + this.idEnumerator.Id + "'");
			}
			else
			{
				PortalLog.LogStringTag(925987938u, ULSCat.msoulscat_SPS_BusinessData, "There is no LastIdFilter for IdEnumerator with Id '" + this.idEnumerator.Id + "'");
			}
		}
		FetchChunk(null);
	}

	internal void FetchChunk(IEntityInstance preceedingEntityInstance)
	{
		IEntityInstanceEnumerator entityInstanceEnumerator = null;
		try
		{
			Method method = idEnumerator.GetMethod();
			ParameterCollection inputParameters = method.GetInputParameters();
			object[] overrideArgs = method.CreateDefaultParameterInstancesInternal(idEnumerator, inputParameters);
			if (lastIdFilter != null)
			{
				if (preceedingEntityInstance != null)
				{
					lastIdFilter.SetValue(preceedingEntityInstance.GetIdentifierValues());
				}
				TypeDescriptorCollection typeDescriptors = lastIdFilter.FilterDescriptor.GetTypeDescriptors();
				foreach (TypeDescriptor item in typeDescriptors)
				{
					Parameter parameter = item.GetParameter();
					for (int i = 0; i < inputParameters.Count; i = checked(i + 1))
					{
						if (inputParameters[i].Id == parameter.Id)
						{
							inputParameters[i].TypeReflector.Set(item, inputParameters[i].GetRootTypeDescriptor(), ref overrideArgs[i], lastIdFilter[item.Id]);
						}
					}
				}
			}
			object obj = method.GetDataClass().Execute(idEnumerator, lobSystemInstance, ref overrideArgs);
			entityInstanceEnumerator = obj as IEntityInstanceEnumerator;
			if (entityInstanceEnumerator == null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8850));
			}
			currentChunk = entityInstanceEnumerator;
		}
		catch (Exception ex)
		{
			entityInstanceEnumerator?.Close();
			if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987939u, ULSCat.msoulscat_SPS_BusinessData, "Closing chunk on Exception: " + ex.ToString());
			}
			throw;
		}
	}
}
