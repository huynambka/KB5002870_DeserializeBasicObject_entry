using System;
using Microsoft.Office.ConversionServices.Conversions;
using Microsoft.Office.Word.Server.Service;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Word.Server.Conversions;

public class ConversionJob : Microsoft.Office.ConversionServices.Conversions.ConversionJob
{
	public new Guid JobId => base.JobId;

	public new ConversionJobSettings Settings => base.Settings;

	public new string Name
	{
		get
		{
			return base.Name;
		}
		set
		{
			base.Name = value;
		}
	}

	public new bool Canceled => base.Canceled;

	public new bool Started => base.Started;

	public new SPUserToken UserToken
	{
		get
		{
			return base.UserToken;
		}
		set
		{
			base.UserToken = value;
		}
	}

	public new Guid? SubscriptionId
	{
		get
		{
			return base.SubscriptionId;
		}
		set
		{
			base.SubscriptionId = value;
		}
	}

	internal override SPUserToken ContextUserToken => UserToken;

	public ConversionJob(WordServiceApplicationProxy serviceApplicationProxy, ConversionJobSettings settings)
		: base(serviceApplicationProxy, settings)
	{
	}

	public ConversionJob(WordServiceApplicationProxy serviceApplicationProxy)
		: this(serviceApplicationProxy, new ConversionJobSettings())
	{
	}

	public ConversionJob(string name)
		: this(WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true).FindProxy(name, throwIfNotFound: true))
	{
	}

	public ConversionJob(Guid id)
		: this(WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true).FindProxy(id, throwIfNotFound: true))
	{
	}

	public ConversionJob(string name, ConversionJobSettings settings)
		: this(WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true).FindProxy(name, throwIfNotFound: true), settings)
	{
	}

	public ConversionJob(Guid id, ConversionJobSettings settings)
		: this(WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true).FindProxy(id, throwIfNotFound: true), settings)
	{
	}

	public new void AddFile(string inputFile, string outputFile)
	{
		base.AddFile(inputFile, outputFile);
	}

	public new void AddFolder(SPFolder inputFolder, SPFolder outputFolder, bool recursion)
	{
		base.AddFolder(inputFolder, outputFolder, recursion);
	}

	public new void AddLibrary(SPList inputList, SPList outputList)
	{
		base.AddLibrary(inputList, outputList);
	}

	public new void Start()
	{
		base.Start();
	}

	public new void Cancel()
	{
		base.Cancel();
	}

	public static void CancelJob(WordServiceApplicationProxy serviceApplicationProxy, Guid jobId, Guid? subscriptionId)
	{
		Microsoft.Office.ConversionServices.Conversions.ConversionJob.CancelJob(serviceApplicationProxy, jobId, subscriptionId);
	}

	public static void CancelJob(string name, Guid jobId, Guid? subscriptionId)
	{
		WordServiceApplicationProxy serviceApplicationProxy = WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true).FindProxy(name, throwIfNotFound: true);
		CancelJob(serviceApplicationProxy, jobId, subscriptionId);
	}

	public static void CancelJob(Guid id, Guid jobId, Guid? subscriptionId)
	{
		WordServiceApplicationProxy serviceApplicationProxy = WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true).FindProxy(id, throwIfNotFound: true);
		CancelJob(serviceApplicationProxy, jobId, subscriptionId);
	}
}
