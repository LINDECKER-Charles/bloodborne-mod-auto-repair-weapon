# Illustration credits

## Game imagery

The screenshots, item and weapon illustrations in these images come from **Bloodborne, © FromSoftware / Sony
Interactive Entertainment**, as published on [bloodborne-wiki.com](https://www.bloodborne-wiki.com). They are used as
fan content to present the mod. They are not covered by the MIT license of the code, and this repository does not
store them as separate files: the rendered plates (`*.png`) are the only place they appear.

To render the plates again, save each image under `src/captures/` with the name below. The page column links to the
wiki page that shows it.

| File | Wiki page |
|---|---|
| `dream-workshop-mist.png` | https://www.bloodborne-wiki.com/2024/08/hunters-dream-gallery.html |
| `dream-graves.png` | https://www.bloodborne-wiki.com/2024/08/hunters-dream-gallery.html |
| `workshop.png` | https://www.bloodborne-wiki.com/2024/08/hunters-dream-gallery.html |
| `yharnam-skyline.png` | https://www.bloodborne-wiki.com/2024/08/central-yharnam-gallery.html |
| `bath-messengers.png` | https://www.bloodborne-wiki.com/2015/03/messengers.html |
| `items/quicksilver-bullets.png` | https://www.bloodborne-wiki.com/2015/03/quicksilver-bullets.html |
| `weapons/saw-cleaver.png` | https://www.bloodborne-wiki.com/2015/03/saw-cleaver.html |
| `weapons/hunter-axe.png` | https://www.bloodborne-wiki.com/2015/03/hunters-axe.html |
| `weapons/threaded-cane.png` | https://www.bloodborne-wiki.com/2015/03/threaded-cane.html |
| `weapons/kirkhammer.png` | https://www.bloodborne-wiki.com/2015/03/kirkhammer.html |

## Item icons

The shop and item icons of `cover.png`, `item.png`, `how-it-works.png` and `banner.png` are the game's own pictures,
decoded from a dump of Bloodborne 1.09 (`dvdroot_ps4/menu/menu_knowledge_<id>.tpf.dcx`, 400×400 BC7) with
`lib/bloodborne-formats` (`Dcx`, `Tpf`, `Ps4Tiling`, `Bc7`). Repair Powder has no picture of its own: it shows the
Empty Phantasm Shell's, the icon the mod gives it by default. Save each one under `src/captures/` with the name below.

| File | Picture | Item |
|---|---|---|
| `items/empty-phantasm-shell.png` | `menu_knowledge_00015` | Empty Phantasm Shell, Repair Powder's icon |
| `items/blood-vial.png` | `menu_knowledge_00146` | Blood Vial |
| `items/quicksilver-bullets-icon.png` | `menu_knowledge_00001` | Quicksilver Bullets |
| `items/molotov-cocktail.png` | `menu_knowledge_00024` | Molotov Cocktail |
| `items/pebble.png` | `menu_knowledge_00021` | Pebble |

The shop excerpt of `item.png` lists the first lineup of the Bath Messengers (`ShopLineupParam` 100000) with the
game's prices, then the line the mod adds.

## Logo

`blr-logo.png` is the logo of [Bloodborne Legendary Run](https://bloodborne-legendary-run.com), the project this
mod belongs to. It is not covered by the MIT license of the code.

## Bloodborne Legendary Run captures

`legendary-run.png` presents the desktop app of Bloodborne Legendary Run with two of its own captures, published on
its site, over the Grand Cathedral. They show game imagery (© FromSoftware / Sony Interactive Entertainment) and are
not versioned either: save them under `src/captures/` with the name below.

| File | Source |
|---|---|
| `grand-cathedral.png` | https://www.bloodborne-wiki.com/2018/03/distant-views.html |
| `blr/desktop.jpg` | https://bloodborne-legendary-run.com/assets/download/desktop-preview-en.jpg |
| `blr/hud.webp` | https://bloodborne-legendary-run.com/assets/landing/pc/hud-en.webp |

## Design

The look comes from the *Bloodborne Legendary Run* design system. Its fonts (SIL OFL 1.1) and engraved ornaments
(CC0) are in `src/vendor/`; see [`src/vendor/README.md`](src/vendor/README.md).
