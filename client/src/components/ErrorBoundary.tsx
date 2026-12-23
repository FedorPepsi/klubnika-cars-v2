import { Component, type ReactNode } from "react";

export class ErrorBoundary extends Component<{ children: ReactNode }> {
  state = { failed: false };

  static getDerivedStateFromError() {
    return { failed: true };
  }

  render() {
    if (this.state.failed) {
      return <div role="alert" className="empty">
        <p>Раздел не удалось отобразить.</p>
        <button onClick={() => this.setState({ failed: false })}>Повторить</button>
      </div>;
    }
    return this.props.children;
  }
}
