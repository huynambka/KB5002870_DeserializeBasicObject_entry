using System;
using System.IO;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPFileCollection))]
internal class SPFileCollectionWrapper : SPWrapperBase<SPFileCollection>, ISPFileCollection
{
	private ISelma selma;

	public ISPFile this[string path]
	{
		get
		{
			SPFile file = base.Underlying[path];
			return selma.Get<ISPFile>((object)new
			{
				underlying = Selma.F<SPFile>((Func<SPFile>)(() => file))
			});
		}
	}

	public SPFileCollectionWrapper(SPFileCollection underlying, ISelma selma)
		: base(underlying, selma)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		this.selma = selma;
	}

	public ISPFile Add(SPResourcePath filePath, Stream contentStream, SPFileCollectionAddParameters parameters)
	{
		SPFile file = base.Underlying.Add(filePath, contentStream, parameters);
		return selma.Get<ISPFile>((object)new
		{
			underlying = Selma.F<SPFile>((Func<SPFile>)(() => file))
		});
	}
}
