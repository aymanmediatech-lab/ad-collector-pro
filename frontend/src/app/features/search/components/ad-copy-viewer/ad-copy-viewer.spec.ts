import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AdCopyViewer } from './ad-copy-viewer';

describe('AdCopyViewer', () => {
  let component: AdCopyViewer;
  let fixture: ComponentFixture<AdCopyViewer>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdCopyViewer],
    }).compileComponents();

    fixture = TestBed.createComponent(AdCopyViewer);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
