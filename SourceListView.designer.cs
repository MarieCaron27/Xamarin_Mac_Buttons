// WARNING
//
// This file has been generated automatically by Rider IDE
//   to store outlets and actions made in Xcode.
// If it is removed, they will be lost.
// Manual changes to this file may not be handled correctly.
//
using Foundation;
using System.CodeDom.Compiler;

namespace boutons
{
	[Register ("SourceListView")]
	partial class SourceListView
	{
		[Outlet]
		AppKit.NSScrollView SourceListDataSource { get; set; }

		void ReleaseDesignerOutlets ()
		{
			if (SourceListDataSource != null) {
				SourceListDataSource.Dispose ();
				SourceListDataSource = null;
			}

		}
	}
}
