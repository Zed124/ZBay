import { createRoot } from "react-dom/client";
import { componentRegistry } from "./registry";

function mountIslands() {
  const nodes = document.querySelectorAll("[data-react-root]");

  nodes.forEach((node) => {
    const name = node.dataset.reactRoot;
    const Component = componentRegistry[name];

    if (!Component) {
      console.warn(`No React component registered for "${name}"`);
      return;
    }

    const props = node.dataset.props ? JSON.parse(node.dataset.props) : {};

    createRoot(node).render(<Component {...props} />);
  });
}

if (document.readyState === "loading") {
  document.addEventListener("DOMContentLoaded", mountIslands);
} else {
  mountIslands();
}
