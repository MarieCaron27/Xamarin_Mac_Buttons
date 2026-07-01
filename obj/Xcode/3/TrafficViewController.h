// WARNING
// This file has been generated automatically by Rider IDE to
// mirror C# types. Changes in this file made by drag-connecting
// from the UI designer will be synchronized back to C#, but
// more complex manual changes may not transfer correctly.


#import <Foundation/Foundation.h>
#import <AppKit/AppKit.h>


@interface TrafficViewController : NSViewController {
	NSButton *_BtnSelectedCar;
	NSButton *_CheckBoxAdjustTimeTraffic;
	NSTextField *_FeedBackLabel;
	NSTextField *_TransportTypeTxtField;
}

@property (nonatomic, retain) IBOutlet NSButton *BtnSelectedCar;

@property (nonatomic, retain) IBOutlet NSButton *CheckBoxAdjustTimeTraffic;

@property (nonatomic, retain) IBOutlet NSTextField *FeedBackLabel;

@property (nonatomic, retain) IBOutlet NSTextField *TransportTypeTxtField;

- (IBAction)BtnRadioPT:(id)sender;

@end
