using System;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPFolderCollection))]
internal class SPFolderCollectionWrapper : SPWrapperBase<SPFolderCollection>, ISPFolderCollection
{
	private ISelma selma;

	public ISPFolder this[string path]
	{
		get
		{
			SPFolder folder = base.Underlying[path];
			return selma.Get<ISPFolder>((object)new
			{
				underlying = Selma.F<SPFolder>((Func<SPFolder>)(() => folder))
			});
		}
	}

	public SPFolderCollectionWrapper(SPFolderCollection underlying, ISelma selma)
		: base(underlying, selma)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		this.selma = selma;
	}

	public ISPFolder Add(string folderName)
	{
		SPFolder folder = base.Underlying.Add(folderName);
		return selma.Get<ISPFolder>((object)new
		{
			underlying = Selma.F<SPFolder>((Func<SPFolder>)(() => folder))
		});
	}
}
