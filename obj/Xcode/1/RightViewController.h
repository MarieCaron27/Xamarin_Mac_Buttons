// WARNING
// This file has been generated automatically by Rider IDE to
// mirror C# types. Changes in this file made by drag-connecting
// from the UI designer will be synchronized back to C#, but
// more complex manual changes may not transfer correctly.


#import <Foundation/Foundation.h>
#import <AppKit/AppKit.h>


@interface RightViewController : NSViewController {
	NSDatePicker *_DateStepper;
	NSTextFieldCell *_FeedBackLabel;
	NSStepper *_Stepper;
}

@property (nonatomic, retain) IBOutlet NSDatePicker *DateStepper;

@property (nonatomic, retain) IBOutlet NSTextFieldCell *FeedBackLabel;

@property (nonatomic, retain) IBOutlet NSStepper *Stepper;

- (IBAction)SegmentButtonPressed:(id)sender;

@end
