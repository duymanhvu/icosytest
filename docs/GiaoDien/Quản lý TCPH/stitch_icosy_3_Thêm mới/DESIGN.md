---
name: ICOSY Administrative System
colors:
  navy-deep: '#001B3F'
  primary-ink: '#004085'
  active-amber: '#F39200'
  bg-canvas: '#F5F7FB'
  bg-surface: '#FFFFFF'
  border-subtle: '#E2E8F0'
  status-pending: '#0891B2'
  status-success: '#166534'
  status-error: '#991B1B'
  text-muted: '#64748B'
  text-heading: '#111827'
typography:
  display-lg:
    fontFamily: Inter
    fontSize: 28px
    fontWeight: '700'
    lineHeight: 34px
    letterSpacing: -0.02em
  headline-md:
    fontFamily: Inter
    fontSize: 20px
    fontWeight: '800'
    lineHeight: 28px
    letterSpacing: -0.01em
  title-sm:
    fontFamily: Inter
    fontSize: 14px
    fontWeight: '700'
    lineHeight: 20px
  body-md:
    fontFamily: Inter
    fontSize: 14px
    fontWeight: '500'
    lineHeight: 20px
  body-sm:
    fontFamily: Inter
    fontSize: 13px
    fontWeight: '400'
    lineHeight: 18px
  label-bold:
    fontFamily: Inter
    fontSize: 12px
    fontWeight: '900'
    lineHeight: 16px
    letterSpacing: 0.1em
  label-xs:
    fontFamily: Inter
    fontSize: 11px
    fontWeight: '600'
    lineHeight: 14px
rounded:
  sm: 0.25rem
  DEFAULT: 0.5rem
  md: 0.75rem
  lg: 1rem
  xl: 1.5rem
  full: 9999px
spacing:
  sidebar-rail: 52px
  sidebar-panel: 220px
  header-height: 83px
  container-padding: 2.5rem
  gap-md: 1.5rem
  gap-sm: 0.75rem
---

## Brand & Style

The brand identity is built on **Trust, Precision, and Institutional Reliability**. It is designed for high-stakes administrative workflows where clarity and efficiency are paramount. 

The design style is **Corporate Modern with a "Soft Enterprise" edge**. It blends the structural rigidity of a traditional financial system with modern UI affordances:
- **Professionalism:** Utilizing a deep Navy and Ivory palette to evoke stability.
- **Visual Hierarchy:** Using high-contrast highlights (Amber/Orange) to guide the eye toward active states and critical tasks without overwhelming the user.
- **Clarity:** Heavy use of whitespace and "Low-Contrast Outlines" to define information boundaries without visual noise.

## Colors

The palette is anchored by **Institutional Navy** (`#004085`) and **Active Amber** (`#F39200`).

- **Primary & Tertiary:** Navy tones are used for structural elements, headers, and primary branding to establish authority.
- **Action/Selection:** Amber is reserved strictly for active navigation states, signifying "You are here" or "This requires attention."
- **Functional Surfaces:** The background uses a very cool-toned grey-blue (`#F5F7FB`) to make white cards pop effectively. 
- **Semantic Feedback:** Status badges utilize high-chroma, low-lightness variants (e.g., Emerald for approval, Crimson for rejection) paired with desaturated tinted backgrounds for maximum legibility.

## Typography

The system relies exclusively on **Inter**, a typeface designed for screen legibility and data density.

- **Weight as Hierarchy:** We use a wide range of weights (from 400 to 900). Table headers use 900-weight uppercase labels with tracking (`0.1em`) to distinguish data attributes from data values.
- **Numerical Data:** Body text is set at 14px for general use, while secondary metadata and breadcrumbs drop to 13px. 
- **Compactness:** For sub-navigation and minor labels, 11px bold text is used to maintain context without consuming vertical space.

## Layout & Spacing

The layout follows a **Multi-Tier Fixed Sidebar** model combined with a **Fluid Content Canvas**.

- **Structure:** A narrow 52px "Icon Rail" handles global modules, while a 220px "Sub-panel" handles contextual navigation. This allows the primary workspace to remain expansive.
- **Vertical Rhythm:** A consistent 83px height is applied to both the logo area and the main header, creating a continuous horizontal alignment across the top of the application.
- **Padding:** High-density data areas (tables) use 16px cell padding, while high-level containers use a more generous 40px (2.5rem) margin to provide "breathing room" for the user.

## Elevation & Depth

Visual depth is achieved through **Tonal Layering and Surface Differentiation** rather than heavy shadows.

- **Level 0 (Canvas):** The base background (`#F5F7FB`).
- **Level 1 (Panels):** Pure white (`#FFFFFF`) containers with a subtle 1px border (`#E2E8F0`). 
- **Level 2 (Interaction):** Shadows are used sparingly (e.g., `shadow-sm` for active buttons or `shadow-lg` with a color tint like `orange-500/20` for active indicators) to provide a tactile feel to interactive elements.
- **In-Set Depth:** Read-only fields use a light grey fill (`#F1F5F9`) to visually "sink" into the surface, signaling they are not editable.

## Shapes

The shape language is **Decidedly Rounded**, balancing the "serious" nature of the data with modern friendliness.

- **Core Containers:** Main content cards use a "3xl" (`24px` to `32px`) corner radius, creating a soft framing effect.
- **Interactive Elements:** Buttons and input fields use a standard "xl" (`12px`) radius.
- **Badges:** Small status chips use a "lg" (`8px`) radius to remain distinct from the more organic curves of primary UI containers.

## Components

### Buttons & Navigation
- **Primary Nav:** Active items feature a full background color (`#F39200`), white text, and a vertical accent bar on the far left.
- **Icon Buttons:** Circular or soft-square frames with subtle hover transitions (e.g., `primary/10` background on hover).

### Data Tables
- **Sticky Headers:** Headers remain fixed during scroll with a distinct background (`#E2E8F0`) and high-contrast uppercase text.
- **Row Hover:** Rows utilize a very subtle primary tint (`primary/0.02`) on hover to assist eye-tracking across wide datasets.

### Status Badges
- **Format:** Small, semi-rounded chips with a `1px` border that matches the text color.
- **Colors:** Light background tints (e.g., `blue-100`) paired with deep ink text (e.g., `blue-800`).

### Input Fields (Read-Only)
- **Styling:** Defined by a `1.5px` border and a solid background fill. Text remains high-contrast but the cursor is set to `not-allowed`.