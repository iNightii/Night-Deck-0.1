namespace PokeIdleMulti;

/// <summary>
/// Prevents Chromium's native HTML title popups from covering adjacent WebView2
/// account panes. Keeps the title text in a data attribute for Echo matching.
/// </summary>
internal static class GameTooltips
{
    public const string SuppressNativeScript = """
        (() => {
          // Applies only to the actual PokeIdle page, not Twitch, Kick or extension popups.
          if (window.top !== window || !/(^|\.)pokeidle\.io$/i.test(location.hostname) ||
              window.__nightDeckTooltipsFixed) return;
          window.__nightDeckTooltipsFixed = true;
          const savedName = 'data-nightdeck-title';
        
          // Chromium paints HTML title tooltips outside the WebView bounds, potentially
          // over other PokeIdle accounts. Suppress only on hover / focus, retaining the
          // original description for the Echo feature and other accessibility helpers.
          function suppress(target) {
            if (!(target instanceof Element)) return;
            for (let el = target; el; el = el.parentElement) {
              if (!el.hasAttribute('title')) continue;
              el.setAttribute(savedName, el.getAttribute('title') || '');
              el.removeAttribute('title');
            }
          }
        
          document.addEventListener('mouseover', event => suppress(event.target), true);
          document.addEventListener('focusin', event => suppress(event.target), true);
        
          // React/the game may update a title while the mouse is already hovering.
          // Watching *only* the title attribute avoids repeatedly scanning the DOM.
          const observer = new MutationObserver(records => {
            for (const record of records) {
              if (record.type !== 'attributes' || !record.target.hasAttribute('title')) continue;
              if (record.target.matches(':hover') || record.target === document.activeElement)
                suppress(record.target);
            }
          });
          function observe() {
            if (document.documentElement) {
              observer.observe(document.documentElement, {
                subtree: true, attributes: true, attributeFilter: ['title']
              });
            }
          }
          if (document.documentElement) observe();
          else document.addEventListener('DOMContentLoaded', observe, { once: true });
        })();
        """;
}
