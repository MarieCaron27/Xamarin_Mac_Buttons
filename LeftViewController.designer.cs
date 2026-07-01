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
	[Register ("LeftViewController")]
	partial class LeftViewController
	{
		[Outlet]
		AppKit.NSComboBox ComboBox { get; set; }

		[Outlet]
		AppKit.NSComboButton DropDownMenu { get; set; }

		[Outlet]
		AppKit.NSPopUpButton PopUpMenu { get; set; }
		
		void ReleaseDesignerOutlets ()
		{
			if (ComboBox != null) {
				ComboBox.Dispose ();
				ComboBox = null;
			}

			if (DropDownMenu != null) {
				DropDownMenu.Dispose ();
				DropDownMenu = null;
			}

			if (PopUpMenu != null) {
				PopUpMenu.Dispose ();
				PopUpMenu = null;
			}

		}
	}
}
