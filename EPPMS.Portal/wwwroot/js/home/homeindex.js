"use strict";

document.addEventListener("DOMContentLoaded", function () {
    const page = document.querySelector(".home-page");
    if (!page) return;

    const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");
    if (reducedMotion.matches || typeof Element.prototype.animate !== "function") return;

    function animate(element, keyframes, options) {
        if (!element || reducedMotion.matches) return;
        element.animate(keyframes, options);
    }

    function initializeHero() {
        animate(page.querySelector(".hero-copy"), [
            { opacity: 0, transform: "translateY(8px)" },
            { opacity: 1, transform: "translateY(0)" }
        ], { duration: 450, easing: "ease-out" });

        animate(page.querySelector(".hero-board"), [
            { opacity: 0, transform: "translateY(6px)" },
            { opacity: 1, transform: "translateY(0)" }
        ], { duration: 500, easing: "ease-out" });
    }

    function initializeKanban() {
        const cards = page.querySelectorAll(".hero-board .work-card");
        cards.forEach((card, index) => {
            animate(card, [
                { opacity: 0.4, transform: "translateY(4px)" },
                { opacity: 1, transform: "translateY(0)" }
            ], {
                duration: 400,
                delay: index * 70,
                easing: "ease-out"
            });
        });
    }

    function initializeCapabilities() {
        const cards = page.querySelectorAll(".capability-card");
        cards.forEach((card, index) => {
            animate(card, [
                { opacity: 0.5, transform: "translateY(4px)" },
                { opacity: 1, transform: "translateY(0)" }
            ], {
                duration: 350,
                delay: index * 55,
                easing: "ease-out"
            });
        });
    }

    function initializeProgressBars() {
        const bars = page.querySelectorAll(".progress-track > span");
        bars.forEach((bar, index) => {
            animate(bar, [
                { transform: "scaleX(0)", transformOrigin: "left center" },
                { transform: "scaleX(1)", transformOrigin: "left center" }
            ], {
                duration: 850,
                delay: 250 + index * 100,
                easing: "cubic-bezier(0.22, 1, 0.36, 1)"
            });
        });
    }

    function initializeMiniKanban() {
        const cards = page.querySelectorAll(".mini-lane > span");
        cards.forEach((card, index) => {
            animate(card, [
                { opacity: 0.4 },
                { opacity: 1 }
            ], {
                duration: 400,
                delay: 150 + index * 70,
                easing: "ease-out"
            });
        });
    }

    function initializeBugLifecycle() {
        const stages = page.querySelectorAll(".bug-preview > div");
        stages.forEach((stage, index) => {
            animate(stage, [
                { opacity: 0.4 },
                { opacity: 1 }
            ], {
                duration: 350,
                delay: 200 + index * 100,
                easing: "ease-out"
            });
        });
    }

    initializeHero();
    initializeKanban();
    initializeCapabilities();
    initializeProgressBars();
    initializeMiniKanban();
    initializeBugLifecycle();
});