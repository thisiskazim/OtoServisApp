import type { ComponentProps } from "react";
import { cn } from "cn";

export function Table({ className, ...props }: ComponentProps<"table">) {
  return (
    <div className="w-full overflow-x-auto">
      <table {...props} className={cn("w-full text-left text-sm", className)} />
    </div>
  );
}

export function TableHead({ className, ...props }: ComponentProps<"th">) {
  return <th scope="col" {...props} className={cn("bg-muted/70 px-5 py-3 text-xs font-medium text-muted-foreground", className)} />;
}

export function TableCell({ className, ...props }: ComponentProps<"td">) {
  return <td {...props} className={cn("border-t px-5 py-4 align-middle", className)} />;
}
