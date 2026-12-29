interface CategoryBarProps {
  categories: string[];
  selectedCategory: string;
  onCategoryChange: (category: string) => void;
}

const CategoryBar = ({
  categories,
  selectedCategory,
  onCategoryChange,
}: CategoryBarProps) => {
  return (
    <section className="border-b border-[var(--eu-border)] bg-[var(--eu-surface)] p-3">

      <h2 className="mb-3 text-xs font-bold uppercase tracking-widest text-[var(--eu-accent)]">
        SOUND CATEGORIES
      </h2>

      <div className="flex gap-2 overflow-x-auto pb-2">
        {categories.map((category) => {
          const active = selectedCategory === category;

          return (
            <button
              key={category}
              type="button"
              onClick={() => onCategoryChange(category)}
              className="eu-btn shrink-0"
              data-variant={active ? "primary" : "secondary"}
              aria-pressed={active}
            >
              {category}
            </button>
          );
        })}
      </div>

    </section>
  );
};

export default CategoryBar;